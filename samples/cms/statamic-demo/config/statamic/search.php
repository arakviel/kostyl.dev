<?php

return [
    'default' => 'default',

    'indexes' => [
        'default' => [
            'driver' => 'local',
            'searchables' => ['collection:pages', 'collection:courses', 'collection:articles'],
            'fields' => ['title', 'summary'],
        ],
        'courses_index' => [
            'driver' => 'local',
            'searchables' => ['collection:courses', 'collection:articles'],
            'fields' => ['title', 'summary', 'level', 'categories'],
        ],
    ],

    'drivers' => [
        'local' => [
            'path' => storage_path('statamic/search'),
        ],
    ],
];
