<!DOCTYPE html>
<html>

<head>
    <meta charset="utf-8">
    <title>School Info - Print</title>
    <style>
        body {
            font-family: sans-serif;
            font-size: 11px;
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
        }

        th {
            font-weight: bold;
            text-align: center;
        }

        td {
            text-align: left;
        }

        .header {
            text-align: center;
            font-weight: bold;
            margin-bottom: 15px;
        }
    </style>
</head>

<body>

    <div class="header">
        <div class="p-0 m-0">ပညာရေးဝန်ကြီးဌာန</div>
        <div class="p-0 m-0">{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($session_year) }}ပညာသင်နှစ်၊
            ကျောင်းပြင်ပအလယ်တန်းပညာရေး(NFPEMS)</div>
        <div class="p-0 m-0">ကျောင်းပြင်ပကျောင်းများစာရင်း</div>
    </div>

    <table>
        <thead>
            <tr>
                <th style="width:40px">စဉ်</th>
                <th>စခန်းအမည်</th>
                <th>ဌာနအမည် / အဖွဲ့အစည်း</th>
                <th>တိုင်းဒေသကြီး / ပြည်နယ်</th>
                <th>ခရိုင်</th>
                <th>မြို့နယ်</th>
            </tr>
        </thead>

        <tbody>
            @foreach($schools as $index => $school)
                <tr>
                    <td style="text-align:center">
                        {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($index + 1) }}
                    </td>
                    <td>{{ $school->school_name }}</td>
                    <td>{{ $school->school_organization }}</td>
                    <td>{{ optional($school->regionState)->region_state_name }}</td>
                    <td>{{ optional($school->distinct)->distinct_name }}</td>
                    <td>{{ optional($school->township)->township_name }}</td>
                </tr>
            @endforeach

            @if($schools->count() == 0)
                <tr>
                    <td colspan="7" style="text-align:center">No Data Found</td>
                </tr>
            @endif
        </tbody>
    </table>

    <script>
        window.onload = () => window.print();
    </script>

</body>

</html>