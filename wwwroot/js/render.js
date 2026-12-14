var TEXT = '\uFE0E';   

function signText(symbol, name) {
    return symbol + TEXT + ' ' + name;
}

function showInfo(text) {
    document.getElementById('info').textContent = text;
}

function showError() {
    showInfo('Не удалось получить данные с сервера. Запустите проект через F5.');
}


function showToday(day, date) {
    var dateText = date.toLocaleDateString('ru-RU', { day: 'numeric', month: 'long', weekday: 'long' });
    document.getElementById('today').innerHTML =
        '<div class="big">' + moonSVG(angleOf(day)) + '</div>' +
        '<div>' +
        '<p class="when">Сегодня, ' + dateText + '</p>' +
        '<h3>' + day.phaseName + '</h3>' +
        '<p class="descr">' + day.description + '</p>' +
        '<p class="sign">Луна в знаке: ' + signText(day.signSymbol, day.sign) + '</p>' +
        '</div>';
}


function showMainPhases(phases) {
    var html = '';
    phases.forEach(function (phase) {
        var time = new Date(phase.timeUtc).toLocaleString('ru-RU', {
            day: 'numeric', month: 'long', hour: '2-digit', minute: '2-digit', timeZone: 'Europe/Moscow'
        });
        html += '<li><b>' + phase.name + '</b><small>' + time + '</small></li>';
    });
    document.getElementById('mainPhases').innerHTML = html;
}

function showDays(days) {
    var html = '';
    days.forEach(function (day) {
        html += '<tr>' +
            '<td>' + Number(day.date.slice(8)) + '</td>' +
            '<td>' + day.phaseName + '</td>' +
            '<td class="sign">' + signText(day.signSymbol, day.sign) + '</td>' +
            '</tr>';
    });
    document.getElementById('days').innerHTML = html;
}

function showMonth(month) {
    var monthName = new Date(month.year, month.month - 1, 1).toLocaleDateString('ru-RU', { month: 'long' });
    document.getElementById('monthTitle').textContent = monthName + ' ' + month.year;
    showMainPhases(month.mainPhases);
    showDays(month.days);
}