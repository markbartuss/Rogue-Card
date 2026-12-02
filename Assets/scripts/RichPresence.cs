using UnityEngine;
using Discord.Sdk;
public class RichPresence : MonoBehaviour
{
    [SerializeField]
    private string details = "In Unity";

    [SerializeField]
    private string state = "Building Rogue Cards";

    private ulong startTimestamp;
    private Client client;
    void Start()
    {
        startTimestamp = (ulong)System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public void UpdateRichPresence(Client discordClient)
    {
        client = discordClient;
        UpdatePresence();
    }
    private void UpdatePresence()
    {
        if (client == null) return;

        Activity activity = new Activity();

        activity.SetType(ActivityTypes.Playing);
        activity.SetDetails(details);
        activity.SetState(state);

        var timestamps = new ActivityTimestamps();
        timestamps.SetStart(startTimestamp);

        activity.SetTimestamps(timestamps);

        client.UpdateRichPresence(activity, OnUpdateRichPresence);
    }

    private void OnUpdateRichPresence(ClientResult result)
    {
        if (result.Successful())
        {
            Debug.Log("Rich presence updated!");
        }
        else
        {
            Debug.LogError($"Failed to update rich presence {result.Error()}");
        }
    }
    public void SetFighting() // sets to fighting when in front of boss
    {
        details = "In Game";
        state = "Fighting Jimmy";
        UpdatePresence();
    }
}