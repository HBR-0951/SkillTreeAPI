using SkillTreeAPI.Core.Models;

namespace SkillTreeAPI.Core.Repositories.MockData;

public static class NotesMockData
{
    public static List<Note> All { get; } = new()
    {
        new Note(
            slug: "linux-file-permissions",
            skillSlug: "linux",
            title: "檔案權限一次搞懂",
            summary: "rwx、umask、setuid 這些數字到底在幹嘛，用幾個實際案例走一遍。",
            date: new DateOnly(2026, 6, 12),
            updated: null,
            tags: new List<string> { "linux", "permissions" },
            contentMarkdown: """
                # 檔案權限一次搞懂

                Linux 的權限模型比想像中簡單，一旦懂了 `rwx` 怎麼對應到 owner / group / other，剩下都是背數字。

                ## 三個數字代表什麼

                `755` 拆開看：

                - 第一碼：owner
                - 第二碼：group
                - 第三碼：other

                每一碼是 `r(4) + w(2) + x(1)` 加起來的結果。

                ## umask 怎麼影響新檔案

                新建立的檔案預設權限會被 `umask` 蓋掉一部分，這也是新手最常搞不懂的地方。

                ### 常見情境

                建立目錄跟建立檔案的預設值不一樣，目錄多了 `x` 才能進得去。
                """),

        new Note(
            slug: "linux-systemd-basics",
            skillSlug: "linux",
            title: "systemd 服務管理入門",
            summary: "unit 檔案怎麼寫、enable 跟 start 的差別、log 去哪裡看。",
            date: new DateOnly(2026, 7, 3),
            updated: new DateOnly(2026, 7, 10),
            tags: new List<string> { "linux", "systemd" },
            contentMarkdown: """
                # systemd 服務管理入門

                寫一個最小可行的 unit 檔案，理解 `enable` 跟 `start` 的差別。

                ## enable vs start

                `enable` 是開機自動啟動，`start` 是現在立刻啟動，兩者互不影響。

                ## 看 log

                用 `journalctl -u <service>` 就能看到這個服務的 log，不用自己找檔案在哪裡。
                """),

        new Note(
            slug: "docker-multi-stage-build",
            skillSlug: "docker",
            title: "Multi-stage build 縮小映像檔",
            summary: "把 build 環境跟 runtime 環境拆開，映像檔可以小一個數量級。",
            date: new DateOnly(2026, 5, 20),
            updated: null,
            tags: new List<string> { "docker", "ci" },
            contentMarkdown: """
                # Multi-stage build 縮小映像檔

                單一 Dockerfile 裡可以宣告多個 `FROM`，最後一個階段才是真正會被打包出去的映像檔。

                ## 為什麼要拆

                build 階段通常需要完整的 SDK，但跑起來只需要 runtime，兩者差可以到好幾百 MB。

                ## 實際案例

                這個 API 專案本身的 `Dockerfile` 就是這樣拆的：`build` 階段用 SDK image 編譯，`final` 階段只從 `publish` 複製產出物。
                """),
    };
}
