<!DOCTYPE html>
<html>

<head>
    <meta charset="utf-8">
    <title>
        {{ $school_classes->schoolClass->class_name ?? 'Grade' }}-{{ $school_classes->id_card_number ?? '-'
        }}-MonthlyCPR
    </title>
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
        @media print {
            a[href]:after {
                content: none !important;
            }
            @page {
                margin: 0;
            }
        }
    </style>
</head>

<body>
    <h3>ကိုယ်ရည်ကိုယ်သွေးကျွမ်းကျင်မှု (5C’s)အကဲဖြတ်မှတ်တမ်း</h3>
    <div style="display: flex;justify-content:space-between; align-items: center; margin: 10px;">
        <p>အမည်- {{ $student->first_name ?? '-' }}</p>
        <p>အတန်း- {{ $school_classes->schoolClass->class_name ?? '-' }}</p>
        <p>ကျောင်း- TOP ONE (က.ပ.က)</p>
    </div>

    <table>
        <thead>
            <tr>
                <th>အကြောင်းအရာ</th>
                @foreach ($months as $month)
                    <th>{{ $month }}</th>
                @endforeach
                <th>Average Grade</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($monthlyGrade as $row)
                <tr>
                    <td>{!! \Mews\Purifier\Facades\Purifier::clean($row['criteria']) !!}</td>
                    @foreach ($months as $month)
                        <td>{{ $row['grades'][$month] }}</td>
                    @endforeach
                    <td></td>
                </tr>
            @endforeach
        </tbody>
    </table>
    <script>
        window.onload = () => window.print();
    </script>
</body>

</html>