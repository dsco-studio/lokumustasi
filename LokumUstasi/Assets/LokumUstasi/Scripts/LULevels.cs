using System.Collections.Generic;
using UnityEngine;

// Bolum tanimi. Satirlar YUKARIDAN ASAGI yazilir. Karakterler:
//  .  normal hucre        _  bosluk (tahta disi)
//  1 2 3  karton kutu (katman)     j  kavanoz     k  kavanoz + serbet
//  s  serbet lekesi       o  bakir ocak         q  ocak + serbet
public class LULevelDef
{
    public int number;
    public int n = 8;
    public string[] rows;
    public int colors = 4;
    public int moves = 20;
    public int rotateMax = 5;        // 0 = bu bolumde cevirme yok
    public int rotateStart = 0;
    public int startSpecials = 0;
    public bool hard;
    public List<LUGoal> goals = new List<LUGoal>();

    public LULevelDef Goal(LUGoalKind kind, int need, int color = -1)
    {
        goals.Add(new LUGoal { kind = kind, need = need, color = color });
        return this;
    }
}

public static class LULevels
{
    public const int Count = 150;

    static readonly string[] Full8 =
    {
        "........", "........", "........", "........", "........", "........", "........", "........"
    };

    public static LULevelDef Get(int number)
    {
        number = Mathf.Clamp(number, 1, 9999);
        var hand = Hand(number);
        if (hand != null) { hand.number = number; return hand; }
        var g = Generate(number);
        g.number = number;
        return g;
    }

    // ---------- Elle yapilan ilk bolumler (ogretici akis) ----------
    static LULevelDef Hand(int n)
    {
        switch (n)
        {
            case 1:
                return new LULevelDef { rows = Full8, colors = 4, moves = 20, rotateMax = 0 }
                    .Goal(LUGoalKind.Color, 12, 0);
            case 2:
                return new LULevelDef { rows = Full8, colors = 4, moves = 22, rotateMax = 0 }
                    .Goal(LUGoalKind.Color, 15, 1).Goal(LUGoalKind.Color, 15, 2);
            case 3:
                return new LULevelDef
                {
                    rows = new[] { "........", "........", "..ssss..", "..ssss..", "..ssss..", "..ssss..", "........", "........" },
                    colors = 4, moves = 22, rotateMax = 0
                }.Goal(LUGoalKind.Syrup, 16);
            case 4:
                // Tepsiyi Cevir tanitimi: gosterge dolu baslar
                return new LULevelDef { rows = Full8, colors = 4, moves = 18, rotateMax = 4, rotateStart = 4 }
                    .Goal(LUGoalKind.Color, 25, 3);
            case 5:
                return new LULevelDef
                {
                    rows = new[] { "........", "........", "........", "........", "11....11", "..1111..", "........", "........" },
                    colors = 4, moves = 22, rotateMax = 5
                }.Goal(LUGoalKind.Box, 8);
            case 6:
                // Ocak tanitimi
                return new LULevelDef
                {
                    rows = new[] { "........", "........", "........", "..o..o..", "........", "........", "........", "........" },
                    colors = 4, moves = 22, rotateMax = 5
                }.Goal(LUGoalKind.Baklava, 2);
            case 7:
                return new LULevelDef
                {
                    rows = new[] { "__....__", "_......_", "..ssss..", "..s..s..", "..s..s..", "..ssss..", "_......_", "__....__" },
                    colors = 4, moves = 24, rotateMax = 5
                }.Goal(LUGoalKind.Syrup, 12).Goal(LUGoalKind.Color, 20, 4);
            case 8:
                return new LULevelDef
                {
                    rows = new[] { "........", "........", ".j....j.", "........", "........", ".j....j.", "........", "........" },
                    colors = 4, moves = 22, rotateMax = 5
                }.Goal(LUGoalKind.Jar, 4).Goal(LUGoalKind.Color, 18, 0);
            case 9:
                return new LULevelDef
                {
                    rows = new[] { "........", "........", "22....22", "..o..o..", "........", "22....22", "........", "........" },
                    colors = 4, moves = 26, rotateMax = 5
                }.Goal(LUGoalKind.Box, 8).Goal(LUGoalKind.Baklava, 2);
            case 10:
                return new LULevelDef
                {
                    rows = new[] { "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss", "ssssssss" },
                    colors = 5, moves = 26, rotateMax = 5, hard = true
                }.Goal(LUGoalKind.Syrup, 64);
        }
        return null;
    }

    // ---------- Uretilen bolumler ----------

    // tahta sekilleri (8x8, '_' bosluk). Simetrik tutulur.
    static readonly string[][] Shapes8 =
    {
        new[] { "........", "........", "........", "........", "........", "........", "........", "........" },
        new[] { "__....__", "_......_", "........", "........", "........", "........", "_......_", "__....__" },
        new[] { "........", "........", "...__...", "..____..", "..____..", "...__...", "........", "........" },
        new[] { "_......_", "........", "........", "___..___", "........", "........", "........", "_......_" },
        new[] { "...__...", "........", "........", "_......_", "_......_", "........", "........", "...__..." },
        new[] { "........", ".______.", "........", "........", "........", "........", ".______.", "........" },
    };

    static readonly string[][] Shapes9 =
    {
        new[] { ".........", ".........", ".........", ".........", ".........", ".........", ".........", ".........", "........." },
        new[] { "___...___", "__.....__", "_......._", ".........", ".........", ".........", "_......._", "__.....__", "___...___" },
        new[] { ".........", ".........", "...___...", "...___...", ".........", "...___...", "...___...", ".........", "........." },
        new[] { "....._...", ".........", ".........", ".........", "_......._", ".........", ".........", ".........", "..._....." },
    };

    static LULevelDef Generate(int number)
    {
        var r = new LURng((uint)(number * 7919 + 17));
        bool big = number > 40;
        int n = big ? 9 : 8;
        var shapes = big ? Shapes9 : Shapes8;
        var shape = shapes[r.Range(0, shapes.Length)];
        var g = new char[n, n];   // [satir (ustten), sutun]
        for (int row = 0; row < n; row++)
            for (int col = 0; col < n; col++)
            {
                string s = shape[row];
                g[row, col] = col < s.Length ? s[col] : '.';
            }

        bool hard = number % 10 == 0 || number % 10 == 6;
        int colors = number < 20 ? 4 : (number < 90 ? 5 : (r.Range(0, 3) == 0 ? 6 : 5));
        var def = new LULevelDef { n = n, colors = colors, rotateMax = number < 30 ? 5 : 6, hard = hard };
        int kind = number % 5;
        int moves;

        switch (kind)
        {
            case 0: // renk toplama
            {
                int a = r.Range(0, colors), b = (a + 1 + r.Range(0, colors - 1)) % colors;
                int need = 18 + number / 5;
                def.Goal(LUGoalKind.Color, need, a);
                if (number > 15) def.Goal(LUGoalKind.Color, need, b);
                moves = 20 + (number > 15 ? 6 : 0);
                break;
            }
            case 1: // serbet
            {
                int h = 2 + r.Range(0, n / 2 - 1);
                int cnt = Fill(g, n, r, 's', h, true);
                def.Goal(LUGoalKind.Syrup, cnt);
                moves = 18 + cnt / 3;
                break;
            }
            case 2: // kutular
            {
                int layers = number < 25 ? 1 : (number < 60 ? 2 : 3);
                int cnt = Rows(g, n, r, (char)('0' + layers), 1 + r.Range(0, 2));
                def.Goal(LUGoalKind.Box, cnt);
                moves = 18 + cnt * layers / 3;
                break;
            }
            case 3: // ocaklar
            {
                int ov = 2 + Mathf.Min(4, number / 25);
                int cnt = Scatter(g, n, r, 'o', ov);
                def.Goal(LUGoalKind.Baklava, cnt + (number > 50 ? cnt : 0));
                moves = 16 + cnt * 3 + (number > 50 ? cnt * 2 : 0);
                break;
            }
            default: // karisik: kavanoz + renk
            {
                int cnt = Scatter(g, n, r, 'j', 3 + number / 30);
                def.Goal(LUGoalKind.Jar, cnt);
                int col = r.Range(0, colors);
                def.Goal(LUGoalKind.Color, 15 + number / 6, col);
                moves = 22 + cnt / 2;
                break;
            }
        }
        if (colors >= 5) moves += 3;
        if (hard) moves -= 2;
        def.moves = Mathf.Clamp(moves, 15, 40);
        def.rows = new string[n];
        for (int row = 0; row < n; row++)
        {
            var sb = new System.Text.StringBuilder(n);
            for (int col = 0; col < n; col++) sb.Append(g[row, col]);
            def.rows[row] = sb.ToString();
        }
        return def;
    }

    // ortadaki h satirlik banda simetrik olarak ch koyar
    static int Fill(char[,] g, int n, LURng r, char ch, int h, bool center)
    {
        int cnt = 0;
        int top = center ? (n - h) / 2 : 0;
        int w = 2 + r.Range(0, n / 2 - 1);
        int left = (n - w * 2) / 2;
        for (int row = top; row < top + h; row++)
            for (int col = 0; col < n; col++)
            {
                if (g[row, col] == '_') continue;
                bool inBand = col >= left && col < n - left;
                if (!inBand) continue;
                g[row, col] = ch; cnt++;
            }
        return cnt;
    }

    // ust kisimda bir iki tam sira kutu
    static int Rows(char[,] g, int n, LURng r, char ch, int count)
    {
        int cnt = 0;
        int start = 1 + r.Range(0, n / 2 - 1);
        for (int k = 0; k < count; k++)
        {
            int row = Mathf.Min(n - 2, start + k * 2);
            for (int col = 0; col < n; col++)
            {
                if (g[row, col] == '_') continue;
                // iki bosluk birak: alttaki hucrelere taslar capraz kayarak ulasabilsin
                if (col == n / 2 - 2 + k % 2 || col == n - 1 - (n / 2 - 2 + k % 2)) continue;
                g[row, col] = ch; cnt++;
            }
        }
        return cnt;
    }

    // simetrik cift cift dagit
    static int Scatter(char[,] g, int n, LURng r, char ch, int want)
    {
        int cnt = 0, guard = 0;
        while (cnt < want && guard++ < 200)
        {
            int row = 1 + r.Range(0, n - 2);
            int col = r.Range(0, n / 2);
            int mir = n - 1 - col;
            if (g[row, col] != '.' || g[row, mir] != '.') continue;
            g[row, col] = ch; cnt++;
            if (mir != col && cnt < want) { g[row, mir] = ch; cnt++; }
        }
        return cnt;
    }
}
