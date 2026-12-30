param([string]$JsonPath)
$data = Get-Content -LiteralPath $JsonPath -Raw -Encoding UTF8 | ConvertFrom-Json
foreach($p in $data.papers){
  $doi = $p.doi
  if([string]::IsNullOrWhiteSpace($doi)){ "NO-DOI`t$($p.year)`t$($p.title)"; continue }
  $enc = [uri]::EscapeDataString($doi)
  $url = "https://api.crossref.org/works/$enc"
  $raw = curl.exe -s --ssl-no-revoke --max-time 25 $url 2>$null
  if(-not $raw){ "FAIL`t$doi`t$($p.title)"; continue }
  try { $j = $raw | ConvertFrom-Json } catch { "PARSE-FAIL`t$doi"; continue }
  if($j.status -ne "ok"){ "NOT-FOUND`t$doi`t$($p.title)"; continue }
  $m = $j.message
  $t = ($m.title -join " ")
  $y = $m.issued.'date-parts'[0][0]
  $jw = ($m.'container-title' -join " ")
  $a = ($t.ToLower() -replace "[^a-z0-9 ]"," ") -split "\s+" | Where-Object { $_ }
  $b = ($p.title.ToLower() -replace "[^a-z0-9 ]"," ") -split "\s+" | Where-Object { $_ }
  $inter = (Compare-Object $a $b -IncludeEqual -ExcludeDifferent).Count
  $union = ($a.Count + $b.Count - $inter)
  $jac = if($union -gt 0){ [math]::Round($inter/$union,2) } else { 0 }
  $flag = if($jac -ge 0.8 -and $y -eq $p.year){ "OK" } elseif($jac -ge 0.6){ "CHECK" } else { "MISMATCH" }
  "{0}`t{1}`t{2}`t{3}`t{4:0.00}`t{5}`t{6}" -f $flag,$p.year,$y,$doi,$jac,$jw,$t
}
