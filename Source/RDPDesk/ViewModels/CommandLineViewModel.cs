using System;
using System.Linq;
using RDPDesk.Models;
using RDPDesk.Settings;
using RDPDesk.Utilities;

namespace RDPDesk.ViewModels;

/// <summary>
/// View model for the command line view.
/// </summary>
public class CommandLineViewModel : ViewModelBase
{
    #region Constructor, load settings

    /// <summary>
    /// Initializes a new instance of the <see cref="CommandLineViewModel"/> class.
    /// </summary>
    public CommandLineViewModel()
    {
        if (!string.IsNullOrEmpty(CommandLineManager.Current.WrongParameter))
        {
            WrongParameter = CommandLineManager.Current.WrongParameter;
            DisplayWrongParameter = true;
        }

        ParameterHelp = CommandLineManager.ParameterHelp;
        ParameterResetSettings = CommandLineManager.ParameterResetSettings;
        ParameterApplication =
            CommandLineManager.GetParameterWithSplitIdentifier(CommandLineManager.ParameterApplication);
        ParameterApplicationValues = string.Join(", ",
            ApplicationManager.GetDefaultList().Select(x => x.Name));
    }

    #endregion

    #region Variables

    /// <summary>
    /// Gets or sets a value indicating whether to display the wrong parameter message.
    /// </summary>
    public bool DisplayWrongParameter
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
    /// Gets or sets the wrong parameter.
    /// </summary>
    public string WrongParameter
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
    /// Gets or sets the help parameter.
    /// </summary>
    public string ParameterHelp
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
    /// Gets or sets the reset settings parameter.
    /// </summary>
    public string ParameterResetSettings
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
    /// Gets or sets the application parameter.
    /// </summary>
    public string ParameterApplication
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
    /// Gets or sets the available application parameter values.
    /// </summary>
    public string ParameterApplicationValues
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

    #endregion

}
