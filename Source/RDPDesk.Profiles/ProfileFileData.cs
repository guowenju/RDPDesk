using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace RDPDesk.Profiles;
/// <summary>
/// Represents the data structure for a profile file, including versioning, backup information, and groups of profiles.
/// </summary>
/// <remarks>This class supports property change notification through the <see cref = "INotifyPropertyChanged"/>
/// interface, allowing consumers to track changes to its properties. The <see cref = "ProfilesChanged"/> property
/// indicates whether the data has been modified since it was last saved, but is not persisted when serializing the
/// object. Use this class to manage and persist user profile data, including handling schema migrations via the <see
///cref = "Version"/> property.</remarks>
public class ProfileFileData : INotifyPropertyChanged
{
    /// <summary>
    ///     Occurs when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler PropertyChanged;
    /// <summary>
    ///     Helper method to raise the <see cref = "PropertyChanged"/> event and mark data as changed.
    /// </summary>
    /// <param name = "propertyName">Name of the property that changed.</param>
    private void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        ProfilesChanged = true;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    ///     Indicates if the profile file data has been modified and needs to be saved.
    ///     This is not serialized to the file.
    /// </summary>
    [JsonIgnore]
    public bool ProfilesChanged { get; set; }

    /// <summary>
    ///     Current RDPDesk profile schema version. The numeric baseline is retained for existing files.
    /// </summary>
    public const int CurrentVersion = 2;
    /// <summary>
    ///     Schema version for handling migrations (see <see cref = "CurrentVersion"/>).
    /// </summary>
    public int Version
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = CurrentVersion;

    /// <summary>
    ///     Date of the last backup (used for daily backup tracking).
    /// </summary>
    public DateTime? LastBackup
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Working copy of groups containing profiles (runtime objects with SecureString passwords).
    ///     This is the single source of truth for profile data in memory.
    ///     Not serialized directly - use <see cref = "GroupsSerializable"/> for JSON serialization.
    /// </summary>
    [JsonIgnore]
    public List<GroupInfo> Groups { get; set; } = [];

    /// <summary>
    ///     Serializable representation of groups for JSON persistence.
    ///     Gets: Converts working Groups to serializable format.
    ///     Sets: Converts deserialized data back to working Groups.
    /// </summary>
    [JsonPropertyName("Groups")]
    public List<GroupInfoSerializable> GroupsSerializable
    {
        get => [..Groups.Select(g => new GroupInfoSerializable(g) { Profiles = [..g.Profiles.Where(p => !p.IsDynamic).Select(p => new ProfileInfoSerializable(p) { RemoteDesktop_Password = p.RemoteDesktop_Password != null ? Utilities.SecureStringHelper.ConvertToString(p.RemoteDesktop_Password) : string.Empty, RemoteDesktop_GatewayServerPassword = p.RemoteDesktop_GatewayServerPassword != null ? Utilities.SecureStringHelper.ConvertToString(p.RemoteDesktop_GatewayServerPassword) : string.Empty })], RemoteDesktop_Password = g.RemoteDesktop_Password != null ? Utilities.SecureStringHelper.ConvertToString(g.RemoteDesktop_Password) : string.Empty, RemoteDesktop_GatewayServerPassword = g.RemoteDesktop_GatewayServerPassword != null ? Utilities.SecureStringHelper.ConvertToString(g.RemoteDesktop_GatewayServerPassword) : string.Empty }).Where(g => !g.IsDynamic)];
        set
        {
            Groups = value?.Select(gs => new GroupInfo(gs) { Profiles = [..(gs.Profiles ?? []).Select(ps => new ProfileInfo(ps) { // A profile is saved in its group: repairs profiles of a group that was renamed only by case
            // (e.g. "servers" -> "Servers"), which kept the old name and couldn't find their group
            Group = gs.Name, TagsCollection = (ps.TagsCollection == null || ps.TagsCollection.Count == 0) && !string.IsNullOrEmpty(ps.Tags) ? new Controls.ObservableSetCollection<string>(ps.Tags.Split([';'], StringSplitOptions.RemoveEmptyEntries)) : ps.TagsCollection, RemoteDesktop_Password = !string.IsNullOrEmpty(ps.RemoteDesktop_Password) ? Utilities.SecureStringHelper.ConvertToSecureString(ps.RemoteDesktop_Password) : null, RemoteDesktop_GatewayServerPassword = !string.IsNullOrEmpty(ps.RemoteDesktop_GatewayServerPassword) ? Utilities.SecureStringHelper.ConvertToSecureString(ps.RemoteDesktop_GatewayServerPassword) : null })], RemoteDesktop_Password = !string.IsNullOrEmpty(gs.RemoteDesktop_Password) ? Utilities.SecureStringHelper.ConvertToSecureString(gs.RemoteDesktop_Password) : null, RemoteDesktop_GatewayServerPassword = !string.IsNullOrEmpty(gs.RemoteDesktop_GatewayServerPassword) ? Utilities.SecureStringHelper.ConvertToSecureString(gs.RemoteDesktop_GatewayServerPassword) : null }).ToList() ?? [];
        }
    }
}
