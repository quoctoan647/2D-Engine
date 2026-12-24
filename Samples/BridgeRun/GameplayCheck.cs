using System.Numerics;
using Engine2D.Core;
using Engine2D.Runtime;

internal static class GameplayCheck
{
    public static int Run(Engine2DWorkspace workspace)
    {
        CheckRebinding(workspace);
        using var session = Engine2DGame.CreateSession(workspace);
        var state = BridgeRunState.For(session.RuntimeScene);
        float step = session.FixedStepSeconds;
        int nextJump = 0;
        float[] jumpFromX = [300, 550, 800];

        for (int frame = 0; frame < 3600 && !state.Won && !state.Lost; frame++)
        {
            Entity2D player = session.RuntimeScene.Entities.Single(entity => entity.Id == "player");
            List<GameKey2D> keys = [GameKey2D.Right];
            if (state.Grounded && nextJump < jumpFromX.Length && player.Position.X >= jumpFromX[nextJump])
            {
                keys.Add(GameKey2D.Space);
                nextJump++;
            }

            session.Advance(step, new InputSnapshot(keys));
            if (player.Position.X >= 1250) break;
        }

        if (!state.Won)
        {
            Entity2D failedPlayer = session.RuntimeScene.Entities.Single(entity => entity.Id == "player");
            Console.Error.WriteLine($"Bridge Run replay did not win (beacons={state.BeaconCount}, player={failedPlayer.Position}, velocity={failedPlayer.Rigidbody?.LinearVelocity}, grounded={state.Grounded}, lost={state.Lost}).");
            return 1;
        }

        session.Advance(step, new InputSnapshot([GameKey2D.R]));
        session.Advance(step, new InputSnapshot());
        state = BridgeRunState.For(session.RuntimeScene);
        bool restarted = !state.Won && state.BeaconCount == 0 && session.RuntimeScene.Entities.Count(entity => entity.Id.StartsWith("beacon-", StringComparison.Ordinal)) == 3;
        if (!restarted)
        {
            Console.Error.WriteLine("Bridge Run did not restore the authored scene after the restart input.");
            return 1;
        }

        Console.WriteLine("Bridge Run gameplay passed: physics movement, all beacons, exit, and restart.");
        return 0;
    }
    private static void CheckRebinding(Engine2DWorkspace workspace)
    {
        var controls = workspace.Settings.InputActions.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        controls["right"] = new InputActionBinding2D { Keys = [GameKey2D.L] };
        controls["jump"] = new InputActionBinding2D { Keys = [GameKey2D.K] };
        controls["restart"] = new InputActionBinding2D { Keys = [GameKey2D.Escape] };
        using var session = Engine2DGame.CreateSession(workspace);
        session.SetInputActionMap(new InputActionMap2D(controls));
        Entity2D player = session.RuntimeScene.Entities.Single(entity => entity.Id == "player");
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.D]));
        if (MathF.Abs(player.Rigidbody!.LinearVelocity.X) > 0.01f)
            throw new InvalidOperationException("Bridge Run still responds to the removed D binding.");
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.L]));
        if (MathF.Abs(player.Rigidbody.LinearVelocity.X - 260) > 0.01f)
            throw new InvalidOperationException("Bridge Run does not respond to the rebound L action.");

        for (int frame = 0; frame < 120; frame++)
            session.Advance(session.FixedStepSeconds, new InputSnapshot());
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.Space]));
        if (player.Rigidbody.LinearVelocity.Y < -100)
            throw new InvalidOperationException("Bridge Run still responds to the removed Space binding.");
        session.Advance(session.FixedStepSeconds, new InputSnapshot());
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.K]));
        if (player.Rigidbody.LinearVelocity.Y > -100)
            throw new InvalidOperationException("Bridge Run does not respond to the rebound K jump action.");

        BridgeRunState.For(session.RuntimeScene).Won = true;
        Scene2D beforeOldRestart = session.RuntimeScene;
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.R]));
        if (!ReferenceEquals(beforeOldRestart, session.RuntimeScene))
            throw new InvalidOperationException("Bridge Run still responds to the removed R restart binding.");
        session.Advance(session.FixedStepSeconds, new InputSnapshot([GameKey2D.Escape]));
        if (ReferenceEquals(beforeOldRestart, session.RuntimeScene) || BridgeRunState.For(session.RuntimeScene).Won)
            throw new InvalidOperationException("Bridge Run does not respond to the rebound restart action.");
        Console.WriteLine("PASS Bridge Run Input Manager: movement, jump and restart rebind; old keys do not trigger.");
    }
}