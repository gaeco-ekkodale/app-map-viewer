// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Services;
using Gaeco.MapViewer.Api.Tests.Shared.Fixtures;
using Gaeco.MapViewer.Api.Utilities;
using NSubstitute;

namespace Gaeco.MapViewer.Api.Tests.Unit.Services;

public class UseCaseVisibilityAnnouncerTests
{
    private static readonly Guid Kept = new("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Hidden = new("22222222-2222-2222-2222-222222222222");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AUseCaseHiddenOrVisibleAgain_ShouldBeAnnouncedAsChanged()
    {
        var progress = new FakeGraphProjectionProgress(Kept, Hidden);
        var changes = Substitute.For<IBuildingChangeNotifier>();
        var announcer = new UseCaseVisibilityAnnouncer(progress, changes);
        await announcer.StartAsync(Ct);
        changes.ClearReceivedCalls();

        progress.Show(Kept);
        changes.Received(1).NotifyChanged(Hidden.ToString());

        progress.Show(Kept, Hidden);
        changes.Received(2).NotifyChanged(Hidden.ToString());
        changes.DidNotReceive().NotifyChanged(Kept.ToString());

        await announcer.StopAsync(Ct);
    }
}
