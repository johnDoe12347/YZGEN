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
    // Convert Number English into Myanmar 12-03-2025 into ၁၂-၀၃-၂-၂၅
    public static function ConvertNoEngToMm($value)
    {
        $eng = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];
        $mm  = ['၀', '၁', '၂', '၃', '၄', '၅', '၆', '၇', '၈', '၉'];
        return str_replace($eng, $mm, $value);
    }

    public static function convertMmDateToWords($date)
    {
        $parts = explode('-', $date);
        if (count($parts) !== 3) {
            return $date;
        }
        $day   = self::mmNumberToWord($parts[0]);
        $monthEng = str_replace(
            ['၀', '၁', '၂', '၃', '၄', '၅', '၆', '၇', '၈', '၉'],
            ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'],
            $parts[1]
        );
        $monthNumber = ltrim($monthEng, '0');
        $year  = self::mmNumberToWord($parts[2]);
        $formatedMonth = self::convertMonthNumberToMonthName($monthNumber);
        return $year . 'ခုနှစ် ' . $formatedMonth . 'လ ' ;
    }

    public static function convertMmDayToWords($date)
    {
        $parts = explode('-', $date);
        if (count($parts) !== 3) {
            return $date;
        }
        $day   = self::mmNumberToWord($parts[0]);
        $monthEng = str_replace(
            ['၀', '၁', '၂', '၃', '၄', '၅', '၆', '၇', '၈', '၉'],
            ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'],
            $parts[1]
        );
        $monthNumber = ltrim($monthEng, '0');
        $year  = self::mmNumberToWord($parts[2]);
        $formatedMonth = self::convertMonthNumberToMonthName($monthNumber);
        return $day . 'ရက်' ;
    }

    public static function mmNumberToWord($number)
    {
        $map = [
            '၀' => 'သုည',
            '၁' => 'တစ်',
            '၂' => 'နှစ်',
            '၃' => 'သုံး',
            '၄' => 'လေး',
            '၅' => 'ငါး',
            '၆' => 'ခြောက်',
            '၇' => 'ခုနှစ်',
            '၈' => 'ရှစ်',
            '၉' => 'ကိုး'
        ];

        $units = [
            1000 => 'ထောင်',
            100  => 'ရာ',
            10   => 'ဆယ်',
        ];

        // Convert Myanmar digits to integer
        $eng = ['၀', '၁', '၂', '၃', '၄', '၅', '၆', '၇', '၈', '၉'];
        $num = str_replace($eng, ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'], $number);
        $num = (int)$num;
        if ($num == 0) return $map['၀'];
        $result = '';
        foreach ($units as $value => $text) {
            if ($num >= $value) {
                $count = floor($num / $value);
                $result .= self::mmNumberToWord(self::ConvertNoEngToMm($count)) . $text;
                $num %= $value;
            }
        }
        if ($num > 0) {
            $digits = str_split((string)$num);
            foreach ($digits as $digit) {
                $mmDigit = self::ConvertNoEngToMm($digit);
                $result .= $map[$mmDigit];
            }
        }
        return $result;
    }

    public static function convertMonthNumberToMonthName($number)
    {
        $map = [
            '1' => 'ဇန်နဝါရီ',
            '2' => 'ဖေဖော်ဝါရီ',
            '3' => 'မတ်',
            '4' => 'ဧပြီ',
            '5' => 'မေ',
            '6' => 'ဇွန်',
            '7' => 'ဇူလိုင်',
            '8' => 'သြဂုတ်',
            '9' => 'စက်တင်ဘာ',
            '10' => 'အောက်တိုဘာ',
            '11' => 'နိုဝင်ဘာ',
            '12' => 'ဒီဇင်ဘာ'
        ];
        if (isset($map[$number])) {
            return $map[$number];
        }
        return (string)$number; // Fallback for numbers greater than 20
    }
}
