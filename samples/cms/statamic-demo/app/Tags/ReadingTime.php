<?php

namespace App\Tags;

use Statamic\Tags\Tags;

class ReadingTime extends Tags
{
    /**
     * {{ reading_time }} — повертає цілу кількість хвилин читання.
     */
    public function index(): int
    {
        $wpm = (int) $this->params->get('wpm', 180);
        $words = $this->countWords();

        return max(1, (int) ceil($words / max(60, $wpm)));
    }

    /**
     * {{ reading_time:badge }} — форматований український бейдж із кількістю слів.
     */
    public function badge(): string
    {
        $minutes = $this->index();
        $words = $this->countWords();

        return "~{$minutes} хв читання ({$words} слів)";
    }

    private function countWords(): int
    {
        $content = $this->context->raw('content') ?? $this->context->value('content');
        $summary = (string) ($this->context->raw('summary') ?? '');
        $raw = trim($summary . ' ' . $this->extractText($content));
        if ($raw === '') {
            return 0;
        }

        return count(preg_split('/\s+/u', $raw, -1, PREG_SPLIT_NO_EMPTY));
    }

    private function extractText(mixed $content): string
    {
        if (is_string($content)) {
            return strip_tags($content);
        }

        if (is_array($content)) {
            $chunks = [];
            array_walk_recursive($content, static function ($val, $key) use (&$chunks) {
                if (is_string($val) && in_array($key, ['text', 'note_text', 'code'], true)) {
                    $chunks[] = strip_tags($val);
                }
            });

            return implode(' ', $chunks);
        }

        return '';
    }
}
