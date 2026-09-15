<?php

namespace App\Helpers;

class NumberHelper
{
    public static function formatByLocale($value)
    {
        if (app()->getLocale() === 'mm') {
            return self::ConvertNoEngToMm($value);
        }
        return $value; // English locale
    }
    public static function ConvertNoEngToMm($value)
    {
        $eng = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];
        $mm  = ['၀', '၁', '၂', '၃', '၄', '၅', '၆', '၇', '၈', '၉'];

        return str_replace($eng, $mm, $value);
    }
}
