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
    <div style="text-align: center;margin-bottom:20px;margin-top:20px;font-weight:bold;">
        <div class="p-0 m-0">ပညာရေးဝန်ကြီးဌာန</div>
        <div class="p-0 m-0">{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($session_year) }} ပညာသင်နှစ်၊
            ကျောင်းပြင်ပအလယ်တန်းပညာရေး(NFPEMS) ကျောင်းသားစာရင်း</div>
        {{-- <div> ကျောင်းပြင်ပမူလတန်းပညာရေး(NFPE)ကျောင်းသားစာရင်း</div> --}}
    </div>
    <table class="table table-bordered">
        <thead style="font-size: 11px">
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
                    <div class="m-0">မွေးသက္ကရာဇ်</div>
                    <div class="m-0">(ရက်-လ-ခုနှစ်)</div>
                </th>
                <th>
                    <div class="m-0">အသက်</div>
                    <div class="m-0">(၃၁-၈-၂၀၂၅)</div>
                </th>
                <th>
                    <div>စာသင်စခန်းအမည်</div>
                    <div>(ကျောင်းပြင်ပ)</div>
                </th>
                {{-- <th>အခြေစိုက်ကျောင်းအမည်(အခြေခံပညာ)</th> --}}
                <th>မြို့နယ်</th>
                <th>ခရိုင်</th>
                <th>တိုင်း/ပြည်နယ်</th>
                <th>
                    <div>တာဝန်ယူ</div>
                    <div>ဆောင်ရွက်သည့်</div>
                    <div>ဌာန/အဖွဲ့အစည်း</div>
                </th>
            </tr>
        </thead>
        <tbody style="font-size: 9px">
            @foreach ($students as $index => $student)
                <tr>
                    <td>{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($index + 1) }}</td>
                    <td style="text-align: left">{{ $student->student_name }}</td>
                    <td>{{ $student->level }}</td>
                    <td>{{ $student->gender }}</td>
                    <td style="text-align: left;">{{ optional($student->parentInfo)->father_name }}</td>
                    <td style="text-align: left">{{ optional($student->parentInfo)->mother_name }}</td>
                    <td>{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($student->dob->format('d-m-Y')) }}</td>
                    @php
                        $dob = $student->dob;
                        $today = now(); // or reference date if needed

                        $years = $today->year - $dob->year;
                        $months = $today->month - $dob->month;

                        if ($months < 0) {
                            $years--;
                            $months += 12;
                        }

                        $ageDisplay = "{$years}နှစ် {$months}လ";
                    @endphp

                    <td>{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($ageDisplay) }}</td>

                    <td style="text-align: left">{{ optional($student->schoolInfo)->school_name }}</td>
                    <td style="text-align: left">
                        {{ optional($student->township)->township_name }}
                    </td>
                    <td style="text-align: left">{{ optional($student->distinct)->distinct_name }}</td>
                    <td style="text-align: left">
                        {{ optional(optional($student->schoolInfo)->regionState)->region_state_name }}
                    </td>
                    <td style="text-align: left">{{ optional($student->schoolInfo)->school_organization }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>
    <script>
        window.onload = () => window.print();
    </script>
</body>

</html>
{{--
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
    <h3>ကျောင်းသား စာရင်း</h3>

    <table>
        <thead>
            <tr>
                <th>#</th>
                <th>အမည်</th>
                <th>Level</th>
                <th>Gender</th>
                <th>မွေးသက္ကရာဇ်</th>
                <th>အဖအမည်</th>
                <th>အမိအမည်</th>
                <th>အဖွဲ့အစည်း</th>
                <th>တိုင်းဒေသကြီး/ပြည်နယ်</th>
            </tr>
        </thead>

        <tbody>
            @foreach ($students as $index => $student)
            <tr>
                <td>{{ $index + 1 }}</td>
                <td>{{ $student->student_name }}</td>
                <td>{{ $student->level }}</td>
                <td>{{ $student->gender }}</td>
                <td>{{ $student->dob }}</td>
                <td>{{ optional($student->parentInfo)->father_name }}</td>
                <td>{{ optional($student->parentInfo)->mother_name }}</td>
                <td>{{ optional($student->schoolInfo)->school_organization }}</td>
                <td>{{ optional(optional($student->schoolInfo)->regionState)->region_state_name }}</td>
            </tr>
            @endforeach
        </tbody>
    </table>

    <script>
        // Automatically trigger print when page loads
        window.onload = () => window.print();
    </script>
</body>

</html> --}}