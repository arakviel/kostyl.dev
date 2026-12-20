<?php

namespace App\Providers;

use App\Listeners\CalculateCourseStats;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\ServiceProvider;
use Statamic\Events\EntrySaved;
use Statamic\Events\EntrySaving;

class AppServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        Event::listen(EntrySaving::class, [CalculateCourseStats::class, 'handleSaving']);
        Event::listen(EntrySaved::class, [CalculateCourseStats::class, 'handleSaved']);
    }
}
