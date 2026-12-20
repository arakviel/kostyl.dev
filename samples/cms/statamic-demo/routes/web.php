<?php

use Illuminate\Support\Facades\Route;

Route::statamic('/courses', 'courses.index', [
    'title' => 'Каталог курсів',
    'layout' => 'layout',
]);

Route::statamic('/enroll', 'enroll', [
    'title' => 'Заявка на навчання',
    'layout' => 'layout',
]);

Route::statamic('/search', 'search', [
    'title' => 'Пошук по порталу',
    'layout' => 'layout',
]);
