using System;
using System.IO;
using UnityEngine;

// PBI 11 and 12: reads and writes the content files the game and backend use, for the admin screen.
// The files are part of the project, so this works in the Unity Editor only. A shared database
// with server-side admin checks is still to be built.
public class AdminContentFiles
{
    public AdminContentStore Store { get; private set; } = new AdminContentStore();

    private readonly string root;

    public AdminContentFiles(string projectRoot = null)
    {
        root = projectRoot ?? Path.GetDirectoryName(Application.dataPath);
    }

    private string Questions => Path.Combine(root, "Assets/Scripts/Checkpoints/QuestionBank.json");
    private string Quotes => Path.Combine(root, "backend/quotes.json");
    // The game's offline copy of the quotes; it must stay identical to the backend's.
    private string OfflineQuotes => Path.Combine(root, "Assets/Resources/ReflectionML/quotes.json");

    public bool TryLoad(out string problem)
    {
        try
        {
            var store = new AdminContentStore();
            store.LoadQuestions(File.ReadAllText(Questions));
            store.LoadQuotes(File.ReadAllText(Quotes));
            Store = store;
            problem = null;
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning(ex.Message);
            problem = "Content files could not be read. Editing works in the Unity Editor only.";
            return false;
        }
    }

    public bool TrySave(out string problem)
    {
        try
        {
            File.WriteAllText(Questions, Store.QuestionsToJson());
            string quotes = Store.QuotesToJson();
            File.WriteAllText(Quotes, quotes);
            File.WriteAllText(OfflineQuotes, quotes);
            problem = null;
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            problem = "Could not save the content files.";
            return false;
        }
    }

    // The offline fallback picks these quotes by ID, so they can be edited but not deleted.
    public bool DeleteQuote(string quoteId, out string error)
    {
        foreach (string valence in new[] { MLAlgorithm.Positive, MLAlgorithm.Neutral, MLAlgorithm.Negative, FallbackQuotes.UnknownValence })
            if (FallbackQuotes.QuoteIdFor(valence) == quoteId)
            {
                error = "The offline fallback needs this quote. Edit it instead.";
                return false;
            }
        return Store.DeleteQuote(quoteId, out error);
    }
}
