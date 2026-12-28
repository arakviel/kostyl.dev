// Рівне фонове навантаження: звіти та пошук із новими запитами.
import http from 'k6/http';

const BASE_URL = __ENV.BASE_URL || 'http://shop:8080';

const rate = (value, exec) => ({
  executor: 'constant-arrival-rate',
  rate: value,
  timeUnit: '1s',
  duration: '2h',
  preAllocatedVUs: 20,
  exec,
});

export const options = {
  scenarios: {
    reports: rate(5, 'report'),
    searches: rate(10, 'search'),
  },
};

export function report() {
  http.get(`${BASE_URL}/report`, { tags: { name: 'report' } });
}

export function search() {
  const query = Math.random().toString(36).slice(2);
  http.get(`${BASE_URL}/search?q=${query}`, { tags: { name: 'search' } });
}
