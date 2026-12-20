<?php

namespace ItAcademy\CourseInsights\Widgets;

use Statamic\Facades\Entry;
use Statamic\Facades\Form;
use Statamic\Widgets\Widget;

class CourseInsights extends Widget
{
    public function html()
    {
        $courses = Entry::query()->where('collection', 'courses')->where('published', true)->get();
        $articlesCount = Entry::query()->where('collection', 'articles')->where('published', true)->count();
        $submissionsCount = Form::find('enrollment')?->submissions()->count() ?? 0;

        $credits = $courses->map(fn ($c) => (int) ($c->get('credits') ?? $c->get('ects') ?? 0))->filter();
        $avgCredits = $credits->isNotEmpty() ? round($credits->avg(), 1) : 0;

        return view('course-insights::widgets.course-insights', [
            'coursesCount' => $courses->count(),
            'articlesCount' => $articlesCount,
            'submissionsCount' => $submissionsCount,
            'avgCredits' => $avgCredits,
            'latestCourses' => $courses->take(3),
        ]);
    }
}
