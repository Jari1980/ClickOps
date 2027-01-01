namespace ClickOps.Worker.Messaging;

public class MqttConnectionState
{
    public TaskCompletionSource Connected { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}
