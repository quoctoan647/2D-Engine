using System.Numerics;
using Engine2D.Core;
using Engine2D.Runtime;

internal static class GameplayCheck
{
    public static int Run(Engine2DWorkspace workspace)
    {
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
}
