<?php

namespace ItAcademy\CourseInsights;

use ItAcademy\CourseInsights\Widgets\CourseInsights;
use Statamic\Providers\AddonServiceProvider;

class ServiceProvider extends AddonServiceProvider
{
    protected $widgets = [
        CourseInsights::class,
    ];

    protected $viewNamespace = 'course-insights';

    public function bootAddon(): void
    {
        $this->loadViewsFrom(__DIR__ . '/../resources/views', 'course-insights');
    }
}
