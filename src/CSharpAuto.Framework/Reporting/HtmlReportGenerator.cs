using System.Globalization;
using System.Net;
using System.Text;
using CSharpAuto.Framework.Config;
using CSharpAuto.Framework.Utils;

namespace CSharpAuto.Framework.Reporting;

public static class HtmlReportGenerator
{
    public static string Generate(TestSettings settings)
    {
        var records = TestRunRecorder.GetSnapshot();
        var reportPath = ArtifactHelper.GetReportPath(settings);
        var reportDir = Path.GetDirectoryName(reportPath)!;

        var total = records.Count;
        var passed = records.Count(r => r.Status.Equals("Passed", StringComparison.OrdinalIgnoreCase));
        var failed = records.Count(r => r.Status.Equals("Failed", StringComparison.OrdinalIgnoreCase));
        var skipped = total - passed - failed;
        var passRate = total > 0 ? Math.Round(passed * 100.0 / total, 1) : 0;
        var wallClockSec = Math.Round((DateTime.UtcNow - TestRunRecorder.RunStartedUtc).TotalSeconds, 2);

        var rows = new StringBuilder();
        foreach (var rec in records)
        {
            var badgeClass = rec.Status.ToLowerInvariant() switch
            {
                "passed" => "pass",
                "failed" => "fail",
                _ => "skip"
            };

            var stepsHtml = new StringBuilder();
            if (rec.Steps.Count > 0)
            {
                stepsHtml.Append("<ol class='step-list'>");
                foreach (var step in rec.Steps)
                {
                    var stepCls = step.Succeeded ? "step-ok" : "step-fail";
                    stepsHtml.Append($"<li class='{stepCls}'><span>{Encode(step.Description)}</span><span class='ms'>{step.DurationMs:F0} ms</span></li>");
                }
                stepsHtml.Append("</ol>");
            }

            var artifactsHtml = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(rec.ScreenshotPath) && File.Exists(rec.ScreenshotPath))
            {
                var rel = Path.GetRelativePath(reportDir, rec.ScreenshotPath).Replace('\\', '/');
                artifactsHtml.Append($"<a class='pill' href='{Encode(rel)}' target='_blank'>Screenshot</a> ");
            }

            if (!string.IsNullOrWhiteSpace(rec.TracePath) && File.Exists(rec.TracePath))
            {
                var rel = Path.GetRelativePath(reportDir, rec.TracePath).Replace('\\', '/');
                artifactsHtml.Append($"<a class='pill' href='{Encode(rel)}' download>Trace (.zip)</a>");
            }

            var errorBlock = string.IsNullOrWhiteSpace(rec.ErrorMessage)
                ? string.Empty
                : $"<pre class='err'>{Encode(rec.ErrorMessage)}\n{Encode(rec.StackTrace ?? string.Empty)}</pre>";

            var consoleBlock = rec.ConsoleErrors.Count == 0
                ? string.Empty
                : $"<div class='console-err'><strong>Console/Page Errors ({rec.ConsoleErrors.Count}):</strong><ul>{string.Join("", rec.ConsoleErrors.Select(e => $"<li>{Encode(e)}</li>"))}</ul></div>";

            var categories = string.Join(" ", rec.Categories.Select(c => $"<span class='tag'>{Encode(c)}</span>"));

            rows.Append($$"""
            <tr data-status="{{badgeClass}}">
              <td><span class="badge {{badgeClass}}">{{Encode(rec.Status)}}</span></td>
              <td>
                <div class="test-title">{{Encode(rec.TestName)}}</div>
                <div class="test-meta">{{Encode(rec.FixtureName)}} {{categories}}</div>
                {{stepsHtml}}
                {{errorBlock}}
                {{consoleBlock}}
              </td>
              <td>{{Encode(rec.Browser)}}</td>
              <td>{{rec.DurationMs.ToString("F0", CultureInfo.InvariantCulture)}} ms</td>
              <td>{{artifactsHtml}}</td>
            </tr>
            """);
        }

        var html = $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="UTF-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1.0" />
          <title>CSharpAuto Test Execution Report</title>
          <style>
            :root { --bg:#0f172a; --card:#1e293b; --border:#334155; --text:#e2e8f0; --muted:#94a3b8; --pass:#22c55e; --fail:#ef4444; --skip:#f59e0b; --accent:#38bdf8; }
            * { box-sizing:border-box; }
            body { margin:0; font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,sans-serif; background:var(--bg); color:var(--text); padding:28px; }
            .wrap { max-width:1280px; margin:0 auto; }
            header { display:flex; justify-content:space-between; align-items:flex-end; flex-wrap:wrap; gap:12px; margin-bottom:24px; }
            h1 { margin:0; font-size:1.75rem; }
            .meta { color:var(--muted); font-size:0.9rem; }
            .cards { display:grid; grid-template-columns:repeat(auto-fit,minmax(170px,1fr)); gap:14px; margin-bottom:24px; }
            .card { background:var(--card); border:1px solid var(--border); border-radius:12px; padding:16px; }
            .card .label { color:var(--muted); font-size:0.8rem; text-transform:uppercase; letter-spacing:.04em; }
            .card .val { font-size:1.8rem; font-weight:700; margin-top:4px; }
            .val.pass { color:var(--pass); } .val.fail { color:var(--fail); } .val.skip { color:var(--skip); }
            .filters { display:flex; gap:8px; margin-bottom:16px; flex-wrap:wrap; }
            .filters button { background:var(--card); color:var(--text); border:1px solid var(--border); padding:8px 14px; border-radius:8px; cursor:pointer; font-weight:600; }
            .filters button.active { border-color:var(--accent); color:var(--accent); }
            table { width:100%; border-collapse:collapse; background:var(--card); border:1px solid var(--border); border-radius:12px; overflow:hidden; }
            th, td { text-align:left; padding:14px 16px; border-bottom:1px solid var(--border); vertical-align:top; }
            th { background:#0b1220; color:var(--muted); font-size:0.8rem; text-transform:uppercase; letter-spacing:.04em; }
            .badge { display:inline-block; padding:4px 10px; border-radius:999px; font-size:0.75rem; font-weight:700; text-transform:uppercase; }
            .badge.pass { background:rgba(34,197,94,.16); color:var(--pass); }
            .badge.fail { background:rgba(239,68,68,.16); color:var(--fail); }
            .badge.skip { background:rgba(245,158,11,.16); color:var(--skip); }
            .test-title { font-weight:600; font-size:0.96rem; }
            .test-meta { color:var(--muted); font-size:0.82rem; margin-top:4px; }
            .tag { background:#0f172a; border:1px solid var(--border); padding:2px 7px; border-radius:6px; font-size:0.72rem; margin-left:6px; }
            .step-list { margin:10px 0 0; padding-left:18px; color:var(--muted); font-size:0.84rem; }
            .step-list li { display:flex; justify-content:space-between; gap:12px; padding:2px 0; }
            .step-list li.step-fail { color:var(--fail); }
            .ms { font-family:ui-monospace,SFMono-Regular,Menlo,monospace; font-size:0.78rem; opacity:.85; }
            .err { background:#1a0d12; border:1px solid rgba(239,68,68,.4); color:#fca5a5; padding:10px; border-radius:8px; overflow-x:auto; font-size:0.78rem; margin-top:10px; }
            .console-err { margin-top:8px; font-size:0.8rem; color:#fcd34d; }
            .pill { display:inline-block; padding:4px 9px; border-radius:6px; background:#0f172a; border:1px solid var(--accent); color:var(--accent); text-decoration:none; font-size:0.78rem; }
          </style>
        </head>
        <body>
          <div class="wrap">
            <header>
              <div>
                <h1>CSharpAuto Test Execution Report</h1>
                <div class="meta">Target: {{Encode(settings.BaseUrl)}} &bull; Browser: {{Encode(settings.Browser)}} &bull; Env: {{Encode(ConfigManager.ActiveEnvironment)}} &bull; Generated: {{DateTime.Now:yyyy-MM-dd HH:mm:ss}}</div>
              </div>
            </header>
            <section class="cards">
              <div class="card"><div class="label">Total Tests</div><div class="val">{{total}}</div></div>
              <div class="card"><div class="label">Passed</div><div class="val pass">{{passed}}</div></div>
              <div class="card"><div class="label">Failed</div><div class="val fail">{{failed}}</div></div>
              <div class="card"><div class="label">Skipped</div><div class="val skip">{{skipped}}</div></div>
              <div class="card"><div class="label">Pass Rate</div><div class="val">{{passRate.ToString("F1", CultureInfo.InvariantCulture)}}%</div></div>
              <div class="card"><div class="label">Wall-Clock Time</div><div class="val">{{wallClockSec.ToString("F2", CultureInfo.InvariantCulture)}}s</div></div>
            </section>
            <div class="filters">
              <button class="active" onclick="filterRows('all', this)">All ({{total}})</button>
              <button onclick="filterRows('pass', this)">Passed ({{passed}})</button>
              <button onclick="filterRows('fail', this)">Failed ({{failed}})</button>
            </div>
            <table>
              <thead>
                <tr><th>Status</th><th>Test Case &amp; Steps</th><th>Browser</th><th>Duration</th><th>Artifacts</th></tr>
              </thead>
              <tbody>
                {{rows}}
              </tbody>
            </table>
          </div>
          <script>
            function filterRows(status, btn) {
              document.querySelectorAll('.filters button').forEach(b => b.classList.remove('active'));
              btn.classList.add('active');
              document.querySelectorAll('tbody tr').forEach(tr => {
                tr.style.display = (status === 'all' || tr.dataset.status === status) ? '' : 'none';
              });
            }
          </script>
        </body>
        </html>
        """;

        File.WriteAllText(reportPath, html, Encoding.UTF8);
        return reportPath;
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
