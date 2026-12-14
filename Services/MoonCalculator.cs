namespace Luna.Services;


public record MoonPosition(double Illumination, double AgeDays, int Octant, int SignIndex, int SignDegree);


public static class MoonCalculator
{
    private const double Rad = Math.PI / 180;

    private static double Norm(double a)
    {
        a %= 360;
        return a < 0 ? a + 360 : a;
    }

    
    private static double Centuries(DateTime utc)
    {
        var ms = (utc - DateTime.UnixEpoch).TotalMilliseconds;
        return (ms / 86400000 + 2440587.5 - 2451545) / 36525;
    }

    private static double SunLongitude(double t)
    {
        var l0 = 280.46646 + 36000.76983 * t;
        var m = (357.52911 + 35999.05029 * t) * Rad;
        var c = 1.914602 * Math.Sin(m) + 0.019993 * Math.Sin(2 * m);
        return Norm(l0 + c);
    }

    private static double MoonLongitude(double t)
    {
        var l = 218.3164477 + 481267.88123421 * t;
        var d = (297.8501921 + 445267.1114034 * t) * Rad;
        var m = (357.5291092 + 35999.0502909 * t) * Rad;
        var mp = (134.9633964 + 477198.8675055 * t) * Rad;
        var f = (93.2720950 + 483202.0175233 * t) * Rad;
        return Norm(l
            + 6.288774 * Math.Sin(mp)
            + 1.274027 * Math.Sin(2 * d - mp)
            + 0.658314 * Math.Sin(2 * d)
            + 0.213618 * Math.Sin(2 * mp)
            - 0.185116 * Math.Sin(m)
            - 0.114332 * Math.Sin(2 * f)
            + 0.058793 * Math.Sin(2 * d - 2 * mp)
            + 0.057066 * Math.Sin(2 * d - m - mp)
            + 0.053322 * Math.Sin(2 * d + mp)
            + 0.045758 * Math.Sin(2 * d - m));
    }

 
    private static double Elongation(DateTime utc)
    {
        var t = Centuries(utc);
        return Norm(MoonLongitude(t) - SunLongitude(t));
    }

    private static double Diff(double e, double target)
    {
        return ((e - target + 540) % 360) - 180;
    }

  
    public static MoonPosition At(DateTime utc)
    {
        var t = Centuries(utc);
        var lon = MoonLongitude(t);
        var e = Norm(lon - SunLongitude(t));
        return new MoonPosition(
            Illumination: (1 - Math.Cos(e * Rad)) / 2,
            AgeDays: e / 360 * 29.530589,
            Octant: (int)Math.Floor(((e + 22.5) % 360) / 45),
            SignIndex: (int)Math.Floor(lon / 30),
            SignDegree: (int)Math.Floor(lon % 30));
    }

    
    public static List<(DateTime TimeUtc, int Index)> FindMainPhases(DateTime fromUtc, DateTime toUtc)
    {
        var result = new List<(DateTime TimeUtc, int Index)>();
        var step = TimeSpan.FromHours(6);
        var prev = Elongation(fromUtc);

        for (var t = fromUtc + step; t <= toUtc; t += step)
        {
            var cur = Elongation(t);
            for (var i = 0; i < 4; i++)
            {
                double target = i * 90;
                var dp = Diff(prev, target);
                var dc = Diff(cur, target);
                if (dp < 0 && dc >= 0 && dc - dp < 90)
                {
                    var lo = t - step;
                    var hi = t;
                    for (var k = 0; k < 30; k++)
                    {
                        var mid = lo + (hi - lo) / 2;
                        if (Diff(Elongation(mid), target) < 0) lo = mid; else hi = mid;
                    }
                    result.Add((lo + (hi - lo) / 2, i));
                }
            }
            prev = cur;
        }

        result.Sort((a, b) => a.TimeUtc.CompareTo(b.TimeUtc));
        return result;
    }
}