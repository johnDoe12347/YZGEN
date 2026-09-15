<!DOCTYPE html>
<html>

<head>
    <meta charset="utf-8">
    <title>Students-Print</title>

    <style>
        body {
            font-family: sans-serif;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
        }

        th,
        td {
            border: 1px solid #000;
            padding: 6px;
            text-align: center;
        }

        h3 {
            text-align: center;
            margin-bottom: 20px;
        }
    </style>

</head>

<body>

    <div style="text-align:center;margin-bottom:20px;margin-top:20px;font-weight:bold;">

        <div>ပညာရေးဝန်ကြီးဌာန</div>

        <div>
            {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($session_year) }}
            ပညာသင်နှစ်၊ ကျောင်းပြင်ပအလယ်တန်းပညာရေး(NFMEMS) ကျောင်းသားစာရင်း
        </div>

        @if($from_date && $to_date)
            <div style="margin-top:5px;font-size:13px;">
                {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($from_date) }}
                မှ
                {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($to_date) }}
                အထိ
            </div>
        @endif

    </div>

    <table>

        <thead style="font-size:11px">

            <tr>

                <th>စဉ်</th>
                <th>အမည်</th>
                <th>Level</th>

                <th>
                    <div>(ကျား/မ/</div>
                    <div>ကိုရင်/သီလရှင်)</div>
                </th>

                <th>အဘအမည်</th>
                <th>အမိအမည်</th>

                <th>
                    <div>မွေးသက္ကရာဇ်</div>
                    <div>(ရက်-လ-ခုနှစ်)</div>
                </th>

                <th>
                    <div>အသက်</div>
                    <div>(၃၁-၈-၂၀၂၅)</div>
                </th>

                <th>
                    <div>စာသင်စခန်းအမည်</div>
                    <div>(ကျောင်းပြင်ပ)</div>
                </th>

                <th>မြို့နယ်</th>
                <th>ခရိုင်</th>
                <th>တိုင်း/ပြည်နယ်</th>

                <th>
                    <div>တာဝန်ယူ</div>
                    <div>ဆောင်ရွက်သည့်</div>
                    <div>ဌာန/အဖွဲ့အစည်း</div>
                </th>
                <th>အကြောင်းပြချက်</th>

            </tr>

        </thead>


        <tbody style="font-size:9px">

            @foreach ($students as $index => $student)

                <tr>

                    <td>
                        {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($index + 1) }}
                    </td>

                    <td style="text-align:left">
                        {{ $student->student_name }}
                    </td>

                    <td>
                        {{ $student->level }}
                    </td>

                    <td>
                        {{ $student->gender }}
                    </td>

                    <td style="text-align:left">
                        {{ optional($student->parentInfo)->father_name }}
                    </td>

                    <td style="text-align:left">
                        {{ optional($student->parentInfo)->mother_name }}
                    </td>

                    <td>
                        {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($student->dob->format('d-m-Y')) }}
                    </td>

                    @php

                        $dob = $student->dob;
                        $today = now();

                        $years = $today->year - $dob->year;
                        $months = $today->month - $dob->month;

                        if ($months < 0) {
                            $years--;
                            $months += 12;
                        }

                        $ageDisplay = "{$years}နှစ် {$months}လ";

                    @endphp

                    <td>
                        {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($ageDisplay) }}
                    </td>

                    <td style="text-align:left">
                        {{ optional($student->schoolInfo)->school_name }}
                    </td>

                    <td style="text-align:left">
                        {{ optional($student->township)->township_name }}
                    </td>

                    <td style="text-align:left">
                        {{ optional($student->distinct)->distinct_name }}
                    </td>

                    <td style="text-align:left">
                        {{ optional(optional($student->schoolInfo)->regionState)->region_state_name }}
                    </td>

                    <td style="text-align:left">
                        {{ optional($student->schoolInfo)->school_organization }}
                    </td>
                    <td style="text-align:left">{{ optional($student->reason)}}</td>

                </tr>

            @endforeach

        </tbody>

    </table>


    <script>
        window.onload = () => window.print();
    </script>

</body>

</html>