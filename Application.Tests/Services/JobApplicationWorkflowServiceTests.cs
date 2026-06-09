using Application.Services;
using Core.Entities;
using Core.Enums;

namespace Application.Tests.Services;

public class JobApplicationWorkflowServiceTests
{
    private readonly JobApplicationWorkflowService _sut = new();
    private readonly DateTime _now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private static JobApplication CreateApplication(ApplicationStatus status = ApplicationStatus.Applied)
        => new() { Status = status, StatusChangedAt = DateTime.UtcNow };

    // ── CanTransition ────────────────────────────────────────────────────────

    [Theory]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.CvViewed)]
    [InlineData(ApplicationStatus.CvViewed, ApplicationStatus.InProcess)]
    [InlineData(ApplicationStatus.InProcess, ApplicationStatus.Interview)]
    [InlineData(ApplicationStatus.InProcess, ApplicationStatus.Finalist)]
    [InlineData(ApplicationStatus.InProcess, ApplicationStatus.Discarded)]
    [InlineData(ApplicationStatus.Interview, ApplicationStatus.Finalist)]
    [InlineData(ApplicationStatus.Interview, ApplicationStatus.Discarded)]
    public void CanTransition_ValidTransitions_ReturnsTrue(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.True(_sut.CanTransition(from, to));
    }

    [Theory]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.InProcess)]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.Finalist)]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.Discarded)]
    [InlineData(ApplicationStatus.Finalist, ApplicationStatus.Discarded)]
    [InlineData(ApplicationStatus.Discarded, ApplicationStatus.Applied)]
    public void CanTransition_InvalidTransitions_ReturnsFalse(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.False(_sut.CanTransition(from, to));
    }

    [Theory]
    [InlineData(ApplicationStatus.Finalist)]
    [InlineData(ApplicationStatus.Discarded)]
    public void CanTransition_TerminalStatuses_AlwaysReturnFalse(ApplicationStatus terminal)
    {
        foreach (ApplicationStatus next in Enum.GetValues<ApplicationStatus>())
        {
            Assert.False(_sut.CanTransition(terminal, next));
        }
    }

    // ── TryApplyStatus ───────────────────────────────────────────────────────

    [Fact]
    public void TryApplyStatus_SameStatus_ReturnsFalseWithError()
    {
        var app = CreateApplication(ApplicationStatus.Applied);

        var result = _sut.TryApplyStatus(app, ApplicationStatus.Applied, _now, out var error);

        Assert.False(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void TryApplyStatus_InvalidTransition_ReturnsFalseWithError()
    {
        var app = CreateApplication(ApplicationStatus.Applied);

        var result = _sut.TryApplyStatus(app, ApplicationStatus.Discarded, _now, out var error);

        Assert.False(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void TryApplyStatus_InProcess_WithoutCvViewed_ReturnsFalseWithError()
    {
        var app = CreateApplication(ApplicationStatus.CvViewed);
        app.CvViewedAt = null;

        var result = _sut.TryApplyStatus(app, ApplicationStatus.InProcess, _now, out var error);

        Assert.False(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void TryApplyStatus_CvViewed_SetsCvViewedAt()
    {
        var app = CreateApplication(ApplicationStatus.Applied);

        var result = _sut.TryApplyStatus(app, ApplicationStatus.CvViewed, _now, out _);

        Assert.True(result);
        Assert.Equal(_now, app.CvViewedAt);
        Assert.Equal(ApplicationStatus.CvViewed, app.Status);
    }

    [Fact]
    public void TryApplyStatus_InProcess_SetsLastRecruiterActionAt()
    {
        var app = CreateApplication(ApplicationStatus.CvViewed);
        app.CvViewedAt = _now.AddHours(-1);

        var result = _sut.TryApplyStatus(app, ApplicationStatus.InProcess, _now, out _);

        Assert.True(result);
        Assert.Equal(_now, app.LastRecruiterActionAt);
        Assert.Equal(ApplicationStatus.InProcess, app.Status);
    }

    [Fact]
    public void TryApplyStatus_ValidTransition_UpdatesStatusChangedAt()
    {
        var app = CreateApplication(ApplicationStatus.Applied);

        _sut.TryApplyStatus(app, ApplicationStatus.CvViewed, _now, out _);

        Assert.Equal(_now, app.StatusChangedAt);
    }

    // ── CanRecruiterViewCandidateContact ─────────────────────────────────────

    [Theory]
    [InlineData(ApplicationStatus.InProcess)]
    [InlineData(ApplicationStatus.Interview)]
    [InlineData(ApplicationStatus.Finalist)]
    public void CanRecruiterViewCandidateContact_CvViewedAndEligibleStatus_ReturnsTrue(ApplicationStatus status)
    {
        var app = CreateApplication(status);
        app.CvViewedAt = _now;

        Assert.True(_sut.CanRecruiterViewCandidateContact(app));
    }

    [Fact]
    public void CanRecruiterViewCandidateContact_NoCvViewedAt_ReturnsFalse()
    {
        var app = CreateApplication(ApplicationStatus.InProcess);
        app.CvViewedAt = null;

        Assert.False(_sut.CanRecruiterViewCandidateContact(app));
    }

    [Theory]
    [InlineData(ApplicationStatus.Applied)]
    [InlineData(ApplicationStatus.CvViewed)]
    [InlineData(ApplicationStatus.Discarded)]
    public void CanRecruiterViewCandidateContact_IneligibleStatus_ReturnsFalse(ApplicationStatus status)
    {
        var app = CreateApplication(status);
        app.CvViewedAt = _now;

        Assert.False(_sut.CanRecruiterViewCandidateContact(app));
    }

    // ── ShouldAutoDiscard ─────────────────────────────────────────────────────

    [Fact]
    public void ShouldAutoDiscard_InProcessAndExpired_ReturnsTrue()
    {
        var app = CreateApplication(ApplicationStatus.InProcess);
        app.StatusChangedAt = _now.AddDays(-15);

        Assert.True(_sut.ShouldAutoDiscard(app, _now, discardAfterDays: 14));
    }

    [Fact]
    public void ShouldAutoDiscard_InProcessNotExpired_ReturnsFalse()
    {
        var app = CreateApplication(ApplicationStatus.InProcess);
        app.StatusChangedAt = _now.AddDays(-5);

        Assert.False(_sut.ShouldAutoDiscard(app, _now, discardAfterDays: 14));
    }

    [Theory]
    [InlineData(ApplicationStatus.Applied)]
    [InlineData(ApplicationStatus.CvViewed)]
    [InlineData(ApplicationStatus.Finalist)]
    [InlineData(ApplicationStatus.Discarded)]
    public void ShouldAutoDiscard_NonInProcessStatus_ReturnsFalse(ApplicationStatus status)
    {
        var app = CreateApplication(status);
        app.StatusChangedAt = _now.AddDays(-30);

        Assert.False(_sut.ShouldAutoDiscard(app, _now));
    }

    [Fact]
    public void ShouldAutoDiscard_ExactlyOnBoundary_ReturnsTrue()
    {
        var app = CreateApplication(ApplicationStatus.InProcess);
        app.StatusChangedAt = _now.AddDays(-14);

        Assert.True(_sut.ShouldAutoDiscard(app, _now, discardAfterDays: 14));
    }
}
