var SYNODIC = 29.530589;   


function angleOf(day) {
    return day.ageDays / SYNODIC * 360;
}

function moonSVG(angle) {
    var r = 22, c = 24;
    var w = angle <= 180 ? angle : 360 - angle;
    var k = Math.cos(w * Math.PI / 180);
    var rx = Math.abs(k) * r;
    var sweep = k > 0 ? 0 : 1;

    var lit = '';
    if (w > 0.8) {
        lit = '<path d="M' + c + ' ' + (c - r) + ' A' + r + ' ' + r + ' 0 0 1 ' + c + ' ' + (c + r) +
            ' A' + rx.toFixed(2) + ' ' + r + ' 0 0 ' + sweep + ' ' + c + ' ' + (c - r) + ' Z" fill="var(--moon)"/>';
    }
    if (angle > 180) lit = '<g transform="translate(48 0) scale(-1 1)">' + lit + '</g>';

    return '<svg viewBox="0 0 48 48" aria-hidden="true">' +
        '<circle cx="24" cy="24" r="22" fill="var(--moon-dark)" stroke="var(--line)" stroke-width="1"/>' + lit + '</svg>';
}