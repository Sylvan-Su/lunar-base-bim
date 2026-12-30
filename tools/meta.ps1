param([string]$Url)
try {
  $r = Invoke-WebRequest -Uri $Url -TimeoutSec 40 -UseBasicParsing -Headers @{ "User-Agent" = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36" }
  $html = $r.Content
  Write-Output ("STATUS=" + $r.StatusCode)
  Write-Output ("LEN=" + $html.Length)
  $keys = @("citation_title","citation_author","citation_journal_title","citation_journal_abbrev","citation_issn","citation_volume","citation_issue","citation_firstpage","citation_lastpage","citation_doi","citation_publication_date","citation_date","dc.title","dc.contributor","dc.date","dc.identifier","citation_abstract","description")
  foreach ($k in $keys) {
    $ms = [regex]::Matches($html, '<meta[^>]+(?:name|property)\s*=\s*["'']' + [regex]::Escape($k) + '["''][^>]*>', 'IgnoreCase')
    foreach ($m in $ms) {
      $c = [regex]::Match($m.Value, 'content\s*=\s*["'']([^"'']*)["'']', 'IgnoreCase')
      if ($c.Success) { Write-Output ($k + " :: " + $c.Groups[1].Value) }
    }
  }
  $t = [regex]::Match($html, '<title>(.*?)</title>', 'Singleline')
  if ($t.Success) { Write-Output ("HTMLTITLE :: " + $t.Groups[1].Value.Trim()) }
} catch {
  Write-Output ("ERR=" + $_.Exception.Message)
}
