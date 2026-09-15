<!DOCTYPE html>
<html>

<head>
    <title>Camp Report</title>

    <style>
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

    <div style="text-align:center;margin-bottom:20px;margin-top:20px;font-weight:bold;">

        <div>ပညာရေးဝန်ကြီးဌာန</div>

        <div>
            {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($session_year) }}
            ပညာသင်နှစ်၊ ကျောင်းပြင်ပအလယ်တန်းပညာရေး(NFPEMS) စာသင်စခန်းစာရင်း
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
        <thead>
            <tr>
                <th>No</th>
                <th>Camp Name</th>
                <th>Organization</th>
                <th>Region</th>
                <th>Distinct</th>
                <th>Township</th>
            </tr>
        </thead>

        <tbody>

            @foreach($schools as $index => $school)
                <tr>
                    <td>{{ $index + 1 }}</td>
                    <td>{{ $school->school_name }}</td>
                    <td>{{ $school->school_organization }}</td>
                    <td>{{ $school->regionState->region_state_name ?? '-' }}</td>
                    <td>{{ $school->distinct->distinct_name ?? '-' }}</td>
                    <td>{{ $school->township->township_name ?? '-' }}</td>
                </tr>
            @endforeach

        </tbody>
    </table>

</body>

</html>