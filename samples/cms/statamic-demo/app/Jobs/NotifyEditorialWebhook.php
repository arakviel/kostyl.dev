<?php

namespace App\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Log;

class NotifyEditorialWebhook implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 3;

    public function __construct(
        public readonly string $entryId,
        public readonly string $collection,
        public readonly string $title,
        public readonly string $url,
    ) {}

    public function handle(): void
    {
        $webhookUrl = config('services.editorial_webhook.url');

        Log::info('Statamic Editorial Event dispatched', [
            'entry_id' => $this->entryId,
            'collection' => $this->collection,
            'title' => $this->title,
            'url' => $this->url,
        ]);

        if (! empty($webhookUrl)) {
            Http::timeout(5)->post($webhookUrl, [
                'event' => 'entry.published',
                'collection' => $this->collection,
                'title' => $this->title,
                'url' => $this->url,
            ]);
        }
    }
}
