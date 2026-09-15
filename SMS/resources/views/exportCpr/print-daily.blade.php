<!DOCTYPE html>
<html>

<head>
    <meta charset="utf-8">
    <title>
        {{ $school_classes->schoolClass->class_name ?? 'Grade' }}-{{ $school_classes->id_card_number ?? '-' }}-DailyCPR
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
    <h3>ပင်ကိုယ်ရည်မှတ်တမ်း</h3>
    <div style="display: flex;justify-content:space-between; align-items: center; margin: 10px;">
        <p>အမည်- {{ $student->first_name ?? '-' }}</p>
        <p>အတန်း- {{ $school_classes->schoolClass->class_name ?? '-' }}</p>
        <p>ကျောင်း- TOP ONE (က.ပ.က)</p>
    </div>

    <table>
        <thead>
            <tr>
                <th>#</th>
                <th style="width: 100px;">ရက်စွဲ</th>
                @foreach ($assessmentCriteria as $type)
                    <th>{!! \Mews\Purifier\Facades\Purifier::clean($type->criteria_name) !!}</th>
                @endforeach
            </tr>
        </thead>
        <tbody>
            @foreach ($dailyGrades as $index => $row)
                <tr>
                    <td>{{$index + 1}}</td>
                    <td>{{ $row['date'] }}</td>
                    @foreach ($assessmentCriteria as $type)
                        <td>{{ $row[$type->criteria_name] ?? '-' }}</td>
                    @endforeach
                </tr>
            @endforeach
        </tbody>
    </table>

    <script>
        window.onload = () => window.print();
    </script>
</body>

</html>