<div class="card p-0 overflow-hidden">
    <div class="flex items-center justify-between px-5 py-4 border-b border-gray-200 dark:border-gray-800">
        <div>
            <h2 class="text-base font-bold text-gray-900 dark:text-white">Аналітика ІТ-Академії</h2>
            <p class="text-xs text-gray-500 mt-0.5">Локальний Statamic Addon: <code>it-academy/course-insights</code></p>
        </div>
        <a href="{{ cp_route('collections.show', 'courses') }}" class="btn btn-sm">Каталог курсів</a>
    </div>

    <div class="grid grid-cols-4 gap-4 p-5">
        <div class="rounded-lg border border-gray-200 p-4 bg-gray-50">
            <div class="text-xs font-medium text-gray-500 uppercase tracking-wide">Активні курси</div>
            <div class="text-2xl font-bold text-blue-600 mt-1">{{ $coursesCount }}</div>
        </div>
        <div class="rounded-lg border border-gray-200 p-4 bg-gray-50">
            <div class="text-xs font-medium text-gray-500 uppercase tracking-wide">Датовані статті</div>
            <div class="text-2xl font-bold text-emerald-600 mt-1">{{ $articlesCount }}</div>
        </div>
        <div class="rounded-lg border border-gray-200 p-4 bg-gray-50">
            <div class="text-xs font-medium text-gray-500 uppercase tracking-wide">Заявки студентів</div>
            <div class="text-2xl font-bold text-amber-600 mt-1">{{ $submissionsCount }}</div>
        </div>
        <div class="rounded-lg border border-gray-200 p-4 bg-gray-50">
            <div class="text-xs font-medium text-gray-500 uppercase tracking-wide">Середнє ECTS</div>
            <div class="text-2xl font-bold text-violet-600 mt-1">{{ $avgCredits }}</div>
        </div>
    </div>
</div>
