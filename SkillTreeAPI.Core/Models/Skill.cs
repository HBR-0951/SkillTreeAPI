using System.Text.Json.Serialization;
using SkillTreeAPI.Core.Enums;

namespace SkillTreeAPI.Core.Models;

public class Skill
{
    // EF Core 只能用建構子綁定 scalar 屬性；Tags/Position/Works/Pending 是 navigation/owned
    // type，必須留給 EF 用 field access 在建構後設值，所以另外提供這個給 EF 專用的建構子。
    // Id 由 DB identity 產生，查詢還原時才會用到這個建構子帶入真實值。
    private Skill(
        long id,
        string slug,
        string name,
        Tier tier,
        string? parent,
        int number,
        int progress,
        string blurb,
        string notesDir,
        int noteCount)
    {
        Id = id;
        Slug = slug;
        Name = name;
        Tier = tier;
        Parent = parent;
        Number = number;
        Progress = progress;
        Blurb = blurb;
        NotesDir = notesDir;
        NoteCount = noteCount;
        Tags = new List<string>();
        Works = new List<Work>();
    }

    public Skill(
        string slug,
        string name,
        Tier tier,
        string? parent,
        int number,
        int progress,
        string blurb,
        List<string> tags,
        Position? position,
        string notesDir,
        int noteCount,
        List<Work> works,
        Pending? pending)
        : this(0, slug, name, tier, parent, number, progress, blurb, notesDir, noteCount)
    {
        Tags = tags;
        Position = position;
        Works = works;
        Pending = pending;
    }

    /// <summary>資料庫 primary key，由 DB identity 自動遞增產生；FE 目前完全不參照這個欄位。</summary>
    public long Id { get; }

    /// <summary>人類可讀、建立後不變的識別碼。parent / URL / notesDir 等所有「參照」都用這個欄位。</summary>
    public string Slug { get; }
    public string Name { get; }
    public Tier Tier { get; }

    /// <summary>前置技能的 Slug；null 代表直接接在 root。</summary>
    public string? Parent { get; }

    [JsonPropertyName("level")]
    public int Number { get; }
    public int Progress { get; }
    public string Blurb { get; }
    public List<string> Tags { get; }
    public Position? Position { get; }
    public string NotesDir { get; }
    public int NoteCount { get; }
    public List<Work> Works { get; }
    public Pending? Pending { get; }
}