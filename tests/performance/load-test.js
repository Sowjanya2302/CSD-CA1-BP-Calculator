import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://127.0.0.1:8081';

export const options = {
    stages: [
        { duration: '10s', target: 5 },
        { duration: '30s', target: 10 },
        { duration: '10s', target: 0 }
    ],

    thresholds: {
        http_req_duration: ['p(95)<1000'],
        http_req_failed: ['rate<0.01'],
        checks: ['rate>0.99']
    }
};

export default function () {
    const home = http.get(`${BASE_URL}/`);

    check(home, {
        'Home page returns HTTP 200': (r) => r.status === 200,
        'Calculator is displayed': (r) =>
            r.body.includes('BP Category Calculator')
    });

    const health = http.get(`${BASE_URL}/health`);

    check(health, {
        'Health endpoint returns HTTP 200': (r) => r.status === 200,
        'Application is healthy': (r) => r.body.includes('Healthy')
    });

    sleep(1);
}