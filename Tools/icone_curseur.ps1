# Dessine l'icone du jeu (Assets/Textures/Icone.png, 512 x 512) et le curseur
# (Assets/Textures/Curseur.png, 32 x 32), dans le style gravure : encre, papier, un accent rouge.
# Icone : une carte a jouer gravee (double filet, losanges) ou un escalier descend dans le noir
# (« deck » + « descent »). Curseur : une fleche a l'encre, papier dedans, hachuree d'un cote.
# Lancer depuis la racine du projet : powershell -File Tools/icone_curseur.ps1
Add-Type -AssemblyName System.Drawing
$ink = [Drawing.Color]::FromArgb(255, 15, 15, 18)
$paper = [Drawing.Color]::FromArgb(255, 247, 245, 237)
$red = [Drawing.Color]::FromArgb(255, 217, 26, 26)

function New-Canvas([int]$size) {
    $bmp = New-Object Drawing.Bitmap($size, $size, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.Clear([Drawing.Color]::Transparent)
    return @($bmp, $g)
}

function Diamond($g, [float]$cx, [float]$cy, [float]$r, $color) {
    $pts = [Drawing.PointF[]]@(
        (New-Object Drawing.PointF($cx, ($cy - $r))), (New-Object Drawing.PointF(($cx + $r), $cy)),
        (New-Object Drawing.PointF($cx, ($cy + $r))), (New-Object Drawing.PointF(($cx - $r), $cy)))
    $g.FillPolygon((New-Object Drawing.SolidBrush($color)), $pts)
}

# Hachures diagonales « / » dans une region (tracees puis decoupees par la region).
function Hatch($g, $region, [float]$spacing, [float]$width, [int]$size) {
    $state = $g.Save()
    $g.SetClip($region, [Drawing.Drawing2D.CombineMode]::Intersect)
    $pen = New-Object Drawing.Pen($ink, $width)
    # Traits sur [-size, size] dans les deux axes (le dessin peut etre centre sur l'origine).
    for ($c = -3 * $size; $c -lt 3 * $size; $c += $spacing) { $g.DrawLine($pen, $c, $size, ($c + 2 * $size), (-$size)) }
    $g.Restore($state)
}

# --- Icone ---------------------------------------------------------------------------------
$S = 512
$bmp, $g = New-Canvas $S
# La carte, un peu inclinee, avec son ombre d'encre.
$g.TranslateTransform(256, 262)
$g.RotateTransform(-6)
$w = 300; $h = 430
$card = New-Object Drawing.RectangleF((-$w / 2), (-$h / 2), $w, $h)
$shadow = New-Object Drawing.RectangleF(($card.X + 14), ($card.Y + 14), $w, $h)
$g.FillRectangle((New-Object Drawing.SolidBrush($ink)), $shadow)
$g.FillRectangle((New-Object Drawing.SolidBrush($paper)), $card)
$g.DrawRectangle((New-Object Drawing.Pen($ink, 10)), $card.X, $card.Y, $card.Width, $card.Height)
$inner = New-Object Drawing.RectangleF(($card.X + 22), ($card.Y + 22), ($w - 44), ($h - 44))
$g.DrawRectangle((New-Object Drawing.Pen($ink, 4)), $inner.X, $inner.Y, $inner.Width, $inner.Height)
foreach ($p in @(@($inner.Left, $inner.Top), @($inner.Right, $inner.Top), @($inner.Left, $inner.Bottom), @($inner.Right, $inner.Bottom))) {
    Diamond $g $p[0] $p[1] 13 $ink
    Diamond $g $p[0] $p[1] 6 $paper
}
# Le puits de l'escalier : une ouverture dont les marches descendent dans le noir.
$well = New-Object Drawing.RectangleF(-92, -150, 184, 250)
$wellPath = New-Object Drawing.Drawing2D.GraphicsPath
$wellPath.AddRectangle($well)
$g.FillPath((New-Object Drawing.SolidBrush($paper)), $wellPath)
# Parois du puits, hachurees ; le fond, encre pleine.
$left = New-Object Drawing.Drawing2D.GraphicsPath
$left.AddPolygon([Drawing.PointF[]]@((New-Object Drawing.PointF(-92, -150)), (New-Object Drawing.PointF(-40, -90)), (New-Object Drawing.PointF(-40, 70)), (New-Object Drawing.PointF(-92, 100))))
$right = New-Object Drawing.Drawing2D.GraphicsPath
$right.AddPolygon([Drawing.PointF[]]@((New-Object Drawing.PointF(92, -150)), (New-Object Drawing.PointF(40, -90)), (New-Object Drawing.PointF(40, 70)), (New-Object Drawing.PointF(92, 100))))
Hatch $g (New-Object Drawing.Region($left)) 9 3 $S
Hatch $g (New-Object Drawing.Region($right)) 6 3.5 $S
# Marches : de plus en plus etroites et sombres vers le fond.
$steps = 6
for ($i = 0; $i -lt $steps; $i++) {
    $t0 = $i / $steps; $t1 = ($i + 1) / $steps
    $y0 = -150 + 220 * $t0; $y1 = -150 + 220 * $t1
    $x0 = 92 - 52 * $t0; $x1 = 92 - 52 * $t1
    $tread = [Drawing.PointF[]]@((New-Object Drawing.PointF((-$x0), $y0)), (New-Object Drawing.PointF($x0, $y0)), (New-Object Drawing.PointF($x1, ($y0 + ($y1 - $y0) * 0.55))), (New-Object Drawing.PointF((-$x1), ($y0 + ($y1 - $y0) * 0.55))))
    $g.FillPolygon((New-Object Drawing.SolidBrush($paper)), $tread)
    $riser = New-Object Drawing.Drawing2D.GraphicsPath
    $riser.AddPolygon([Drawing.PointF[]]@((New-Object Drawing.PointF((-$x1), ($y0 + ($y1 - $y0) * 0.55))), (New-Object Drawing.PointF($x1, ($y0 + ($y1 - $y0) * 0.55))), (New-Object Drawing.PointF($x1, $y1)), (New-Object Drawing.PointF((-$x1), $y1))))
    Hatch $g (New-Object Drawing.Region($riser)) ([Math]::Max(3, 9 - $i)) 3 $S
    $g.DrawPolygon((New-Object Drawing.Pen($ink, 3)), $tread)
}
$g.FillRectangle((New-Object Drawing.SolidBrush($ink)), -40, 70, 80, 30)
$g.FillPolygon((New-Object Drawing.SolidBrush($ink)), [Drawing.PointF[]]@((New-Object Drawing.PointF(-40, 70)), (New-Object Drawing.PointF(40, 70)), (New-Object Drawing.PointF(92, 100)), (New-Object Drawing.PointF(-92, 100))))
$g.DrawRectangle((New-Object Drawing.Pen($ink, 6)), $well.X, $well.Y, $well.Width, $well.Height)
# Bandeau sous le puits, et l'accent rouge.
$band = New-Object Drawing.RectangleF(-118, 122, 236, 40)
$g.FillRectangle((New-Object Drawing.SolidBrush($paper)), $band)
$g.DrawRectangle((New-Object Drawing.Pen($ink, 4)), $band.X, $band.Y, $band.Width, $band.Height)
Diamond $g 0 142 13 $red
Diamond $g -60 142 5 $ink
Diamond $g 60 142 5 $ink
Diamond $g 0 -184 11 $red
$g.Dispose()
$bmp.Save((Join-Path (Get-Location) 'Assets/Textures/Icone.png'), [Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()

# --- Curseur -------------------------------------------------------------------------------
$C = 32
$bmp, $g = New-Canvas $C
$arrow = [Drawing.PointF[]]@(
    (New-Object Drawing.PointF(2, 2)), (New-Object Drawing.PointF(2, 24)), (New-Object Drawing.PointF(8, 19)),
    (New-Object Drawing.PointF(12, 28)), (New-Object Drawing.PointF(16, 26)), (New-Object Drawing.PointF(12, 17)),
    (New-Object Drawing.PointF(20, 17)))
$g.FillPolygon((New-Object Drawing.SolidBrush($paper)), $arrow)
# Moitie droite de la fleche hachuree (l'ombre de la gravure).
$half = New-Object Drawing.Drawing2D.GraphicsPath
$half.AddPolygon([Drawing.PointF[]]@((New-Object Drawing.PointF(2, 2)), (New-Object Drawing.PointF(20, 17)), (New-Object Drawing.PointF(12, 17)), (New-Object Drawing.PointF(16, 26)), (New-Object Drawing.PointF(12, 28)), (New-Object Drawing.PointF(9, 21))))
Hatch $g (New-Object Drawing.Region($half)) 3 1 $C
$pen = New-Object Drawing.Pen($ink, 2)
$pen.LineJoin = [Drawing.Drawing2D.LineJoin]::Miter
$g.DrawPolygon($pen, $arrow)
$g.FillEllipse((New-Object Drawing.SolidBrush($red)), 1, 1, 3, 3)
$g.Dispose()
$bmp.Save((Join-Path (Get-Location) 'Assets/Textures/Curseur.png'), [Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
'Icone et curseur dessines.'
