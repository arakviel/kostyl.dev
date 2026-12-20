<?php

namespace App\Scopes;

use Statamic\Query\Scopes\Scope;

class ActiveCourses extends Scope
{
    /**
     * {{ collection:courses query_scope="active_courses" only_free="true" }}
     */
    public function apply($query, $values): void
    {
        $query->where('published', true);

        if (! empty($values['only_free']) && $values['only_free'] !== 'false') {
            $query->where('is_free', true);
        }

        if (! empty($values['min_credits'])) {
            $query->where('credits', '>=', (int) $values['min_credits']);
        }
    }
}
