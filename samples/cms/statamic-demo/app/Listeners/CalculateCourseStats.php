<?php

namespace App\Listeners;

use App\Jobs\NotifyEditorialWebhook;
use Statamic\Events\EntrySaved;
use Statamic\Events\EntrySaving;

class CalculateCourseStats
{
    public function handleSaving(EntrySaving $event): void
    {
        $entry = $event->entry;
        if (! in_array($entry->collectionHandle(), ['courses', 'articles'], true)) {
            return;
        }

        $content = $entry->get('content');
        $text = is_string($content) ? strip_tags($content) : json_encode($content, JSON_UNESCAPED_UNICODE);
        $words = count(preg_split('/\s+/u', trim((string) $text), -1, PREG_SPLIT_NO_EMPTY));

        $entry->set('reading_minutes', max(1, (int) ceil($words / 180)));
    }

    public function handleSaved(EntrySaved $event): void
    {
        $entry = $event->entry;
        if (! $entry->published() || ! in_array($entry->collectionHandle(), ['courses', 'articles'], true)) {
            return;
        }

        NotifyEditorialWebhook::dispatch(
            entryId: (string) $entry->id(),
            collection: $entry->collectionHandle(),
            title: (string) $entry->get('title'),
            url: (string) $entry->absoluteUrl(),
        );
    }
}
