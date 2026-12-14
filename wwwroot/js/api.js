

function getJson(url) {
    return fetch(url).then(function (response) {
        if (!response.ok) throw new Error('HTTP ' + response.status);
        return response.json();
    });
}

function dayUrl(year, month, day) {
    return '/api/moon/day/' + year + '/' + month + '/' + day;
}

function monthUrl(year, month) {
    return '/api/moon/month/' + year + '/' + month;
}