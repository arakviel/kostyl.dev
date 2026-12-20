<?php

namespace App\Modifiers;

use Statamic\Modifiers\Modifier;

class UkPlural extends Modifier
{
    /**
     * Українське відмінювання іменників після числівників.
     * Приклад: {{ credits | uk_plural:'кредит,кредити,кредитів' }}
     */
    public function index(mixed $value, array $params, array $context): string
    {
        $n = abs((int) $value);
        $forms = isset($params[0]) ? array_map('trim', explode(',', $params[0])) : ['елемент', 'елементи', 'елементів'];
        if (count($forms) < 3) {
            return "{$value} " . ($forms[0] ?? '');
        }

        $mod100 = $n % 100;
        $mod10 = $n % 10;

        if ($mod100 >= 11 && $mod100 <= 19) {
            $word = $forms[2];
        } elseif ($mod10 === 1) {
            $word = $forms[0];
        } elseif ($mod10 >= 2 && $mod10 <= 4) {
            $word = $forms[1];
        } else {
            $word = $forms[2];
        }

        return "{$value} {$word}";
    }
}
