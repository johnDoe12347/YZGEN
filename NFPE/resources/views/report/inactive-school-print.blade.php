<!DOCTYPE html>
<html>

<head>
    <meta charset="utf-8">
    <title>Inactive Schools</title>

    <style>
        body {
            font-family: sans-serif;
        }

        table {
            width: 100%;
            border-collapse: collapse;
        }

        th,
        td {
            border: 1px solid #000;
            padding: 5px;
            font-size: 12px;
        }

        h3 {
            text-align: center;
        }
    </style>
</head>

<body>

    <div style="text-align:center;margin-bottom:20px;margin-top:20px;font-weight:bold;">

        <div>ပညာရေးဝန်ကြီးဌာန</div>

        <div>
            {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($session_year) }}
            ပညာသင်နှစ်၊ ကျောင်းပြင်ပအလယ်တန်းပညာရေး(NFPE)
        </div>
        <div>ပိတ်သိမ်းသွားသောစာသင်စခန်းစာရင်း</div>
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
                <th>Inactive Date</th>
                <th>Reason</th>
            </tr>
        </thead>

        <tbody>
            @foreach($schools as $index => $school)
                <tr>
                    <td>{{ $index + 1 }}</td>
                    <td>{{ $school->school_name }}</td>
                    <td>{{ $school->school_organization }}</td>
                    <td>{{ optional($school->regionState)->region_state_name }}</td>
                    <td>{{ optional($school->distinct)->distinct_name }}</td>
                    <td>{{ optional($school->township)->township_name }}</td>
                    <td>{{ $school->inactive_date }}</td>
                    <td>{{ $school->inactive_reason }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    <script>
        window.onload = () => window.print();
    </script>

</body>

</html>