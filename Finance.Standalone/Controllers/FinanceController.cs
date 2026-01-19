using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Text.Encodings.Web;

[Authorize]
public sealed class FinanceController : Controller
{
    [Authorize(Roles = "FinanceOfficer")]
    [HttpGet("/Finance/Dashboard")]
    public IActionResult Dashboard()
    {
        var roles = string.Join(", ",
            User.Claims.Where(c => c.Type == "role").Select(c => c.Value));

        // Avoid HTML injection in name/roles
        var nameSafe = HtmlEncoder.Default.Encode(User.Identity?.Name ?? "User");
        var rolesSafe = HtmlEncoder.Default.Encode(string.IsNullOrWhiteSpace(roles) ? "—" : roles);

        return Content($@"
<!doctype html>
<html lang='en'>
<head>
  <meta charset='utf-8' />
  <meta name='viewport' content='width=device-width, initial-scale=1' />
  <title>Finance Dashboard</title>

  <!-- Bootstrap 5 (quick modern styling) -->
  <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css' rel='stylesheet'>

  <style>
    body {{
      background: radial-gradient(1200px 600px at 10% 10%, rgba(13,110,253,.10), transparent 60%),
                  radial-gradient(1000px 600px at 90% 20%, rgba(32,201,151,.10), transparent 55%),
                  #0b1220;
      color: #e6edf7;
      min-height: 100vh;
    }}
    .glass {{
      background: rgba(255,255,255,.06);
      border: 1px solid rgba(255,255,255,.10);
      backdrop-filter: blur(10px);
      border-radius: 16px;
    }}
    .muted {{ color: rgba(230,237,247,.75); }}
    .link-card {{
      text-decoration: none;
      color: inherit;
      transition: transform .12s ease, border-color .12s ease;
      border: 1px solid rgba(255,255,255,.10);
      border-radius: 14px;
      background: rgba(255,255,255,.04);
      display: block;
      height: 100%;
    }}
    .link-card:hover {{
      transform: translateY(-2px);
      border-color: rgba(13,110,253,.45);
    }}
    .pill {{
      font-size: .85rem;
      border: 1px solid rgba(255,255,255,.14);
      background: rgba(255,255,255,.06);
      border-radius: 999px;
      padding: .35rem .6rem;
      display: inline-block;
    }}
  </style>
</head>

<body>
  <div class='container py-5'>
    <div class='glass p-4 p-md-5'>
      <div class='d-flex flex-column flex-md-row gap-3 align-items-md-center justify-content-between'>
        <div>
          <h1 class='h3 mb-1'>Finance Dashboard</h1>
          <div class='muted'>Welcome back, <span class='fw-semibold text-white'>{nameSafe}</span></div>
        </div>

        <div class='d-flex gap-2 align-items-center'>
          <span class='pill'>Roles: {rolesSafe}</span>
          <a class='btn btn-outline-light' href='/logout'>Logout</a>
        </div>
      </div>

      <hr class='border-light border-opacity-10 my-4' />

      <div class='row g-3'>
        <div class='col-12 col-md-6'>
          <a class='link-card p-4' href='/Finance/Costing/Submit'>
            <div class='d-flex justify-content-between align-items-start'>
              <div>
                <div class='fw-semibold mb-1'>Costing Submission</div>
                <div class='muted'>Submit and track costing requests.</div>
              </div>
              <span class='badge text-bg-primary'>Open</span>
            </div>
          </a>
        </div>

        <div class='col-12 col-md-6'>
          <a class='link-card p-4' href='/Finance/Material/Available'>
            <div class='d-flex justify-content-between align-items-start'>
              <div>
                <div class='fw-semibold mb-1'>Available To Allocate</div>
                <div class='muted'>View materials available for allocation.</div>
              </div>
              <span class='badge text-bg-success'>View</span>
            </div>
          </a>
        </div>
      </div>

      <div class='mt-4 muted small'>
        Tip: Razor Views can reuse your site layout and components.
      </div>
    </div>
  </div>
</body>
</html>
", "text/html");
    }
}
