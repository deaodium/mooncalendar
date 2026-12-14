
var now = new Date();
var year = now.getFullYear();
var month = now.getMonth() + 1;
var day = now.getDate();

var todayUrl = dayUrl(year, month, day);
var calendarUrl = monthUrl(year, month);

Promise.all([getJson(todayUrl), getJson(calendarUrl)])
    .then(function (results) {
        showToday(results[0], now);
        showMonth(results[1]);
    })
    .catch(showError);