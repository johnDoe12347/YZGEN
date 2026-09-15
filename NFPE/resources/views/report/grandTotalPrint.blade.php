<!DOCTYPE html>
<html>

<head>
    <title>Grand Total Report</title>

    <style>
        @page {
            margin: 10mm;
        }

        @media print {
            body {
                margin: 0;
            }
        }

        body {
            font-family: Arial;
            font-size: 12px;
        }

        table {
            width: 100%;
            border-collapse: collapse;
        }

        table,
        th,
        td {
            border: 1px solid black;
        }

        th,
        td {
            padding: 6px;
            text-align: left;
        }

        th {
            background: #eee;
        }
    </style>
</head>

<body onload="window.print()">

    <h3 style="text-align:center">ပညာရေးဝန်ကြီးဌာန၊ ကျောင်းပြင်ပနှင့်တစ်သတ်တာဦးစီးဌာန</h3>
    <h3 style="text-align:center">{{ $session_year }} ပညာသင်နှစ်၊ ကျောင်းပြင်ပအလယ်တန်းပညာရေး စာရင်းအချက်အလက်များ</h3>
    <h3 style="text-align:center">{{ $month }}လချုပ်</h3>
    <table>
        <thead>
            <tr>
                <th>စဉ်</th>
                <th>တိုင်းဒေသကြီး / ပြည်နယ်</th>
                <th>ခရိုင်</th>
                <th>မြို့နယ်</th>
                <th>စခန်း</th>
                <th>ပထမဆင့်ကျောင်းသား</th>
                <th>ဒုတိယဆင့်ကျောင်းသား</th>
                <th>တတိယဆင့်ကျောင်းသား</th>
                <th>စုစုပေါင်းကျောင်းသား</th>
                <th>အဖွဲ့အစည်း</th>
            </tr>
        </thead>

        <tbody>
            @php
                $regionSerial = 1;
                $groups = collect($grands)->groupBy('region_name');
            @endphp

            @foreach($groups as $regionName => $rows)

                @php
                    $rowCount = count($rows);
                    $first = true;

                    $totalLevel1 = $rows->sum('level1_count');
                    $totalLevel2 = $rows->sum('level2_count');
                    $totalLevel3 = $rows->sum('level3_count');
                    $totalStudents = $rows->sum('total_students');

                    $localeIsMm = app()->getLocale() == 'mm';
                    $numberConvert = function ($number) use ($localeIsMm) {
                        return $localeIsMm ? \App\Helpers\NumberHelper::ConvertNoEngToMm($number) : $number;
                    };
                    $distinctCount = $rows->unique(fn($i) => $i->region_name . '-' . $i->distinct_name)->count();

                    $townshipCount = $rows->unique(fn($i) => $i->region_name . '-' . $i->distinct_name . '-' . $i->township_name)->count();

                    $campCount = $rows->unique(fn($i) => $i->region_name . '-' . $i->distinct_name . '-' . $i->township_name . '-' . $i->camp_name)->count();
                @endphp

                @foreach($rows as $index => $row)
                    <tr>
                        @if($first)
                            <td rowspan="{{ $rowCount }}">{{ $numberConvert($regionSerial) }}</td>
                            <td rowspan="{{ $rowCount }}">{{ $regionName }}</td>
                        @endif

                        <td>{{ $row->distinct_name ?? '-' }}</td>
                        <td>{{ $row->township_name ?? '-' }}</td>
                        <td>{{ $row->camp_name ?? '-' }}</td>
                        <td>{{ $numberConvert($row->level1_count ?? 0) }}</td>
                        <td>{{ $numberConvert($row->level2_count ?? 0) }}</td>
                        <td>{{ $numberConvert($row->level3_count ?? 0) }}</td>
                        <td>{{ $numberConvert($row->total_students ?? 0) }}</td>

                        @if($first)
                            <td rowspan="{{ $rowCount }}">{{ $row->school_organization ?? '-' }}</td>
                        @endif
                    </tr>

                    @php $first = false; @endphp
                @endforeach

                {{-- Total Row --}}
                <tr style="background-color:#92D050; font-weight:bold;">
                    <td></td>
                    <td>{{ $regionName }}ချုပ်</td>
                    <td>{{ $numberConvert($distinctCount) }}</td>
                    <td>{{ $numberConvert($townshipCount) }}</td>
                    <td>{{ $numberConvert($campCount) }}</td>
                    <td>{{ $numberConvert($totalLevel1) }}</td>
                    <td>{{ $numberConvert($totalLevel2) }}</td>
                    <td>{{ $numberConvert($totalLevel3) }}</td>
                    <td>{{ $numberConvert($totalStudents) }}</td>
                    <td></td>
                </tr>

                @php $regionSerial++; @endphp

            @endforeach
        </tbody>
    </table>

</body>

</html>