<!DOCTYPE html>
<html>

<head>
    <meta charset="utf-8">
    <title>Daily 5C - {{ \Carbon\Carbon::parse($date)->format('d-m-Y') }}</title>

    <style>
        body {
            font-family: sans-serif;
            font-size: 13px;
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
            margin-bottom: 10px;
        }

        .class-header {
            margin-top: 25px;
            font-weight: bold;
        }

        .info-row {
            display: flex;
            justify-content: space-between;
            margin: 8px 0;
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

    <h3>ပင်ကိုယ်ရည်မှတ်တမ်း (Daily 5C)</h3>

    @foreach ($groupedByClass as $classRecords)
        @php
            $className = optional($classRecords->first()->class)->class_name ?? '-';
            $students = $classRecords->groupBy('student_id');
        @endphp

        <div class="class-header">
            အတန်း - {{ $className }}
        </div>

        <table>
            <thead>
                <tr>
                    <th style="width:40px">#</th>
                    <th style="width:180px">အမည်</th>
                    @foreach ($criteria as $c)
                        <th>{!! \Mews\Purifier\Facades\Purifier::clean($c->criteria_name) !!}</th>
                    @endforeach
                </tr>
            </thead>
            <tbody>
                @foreach ($students as $index => $studentRecords)
                    @php
                        $student = $studentRecords->first()->student;
                        $grades = $studentRecords->keyBy('assessment_criteria_id');
                    @endphp
                    <tr>
                        <td>{{ $loop->iteration }}</td>
                        <td style="text-align:left">
                            {{ $student->first_name ?? '-' }}
                        </td>
                        @foreach ($criteria as $c)
                            <td>{{ $grades[$c->id]->grade ?? '-' }}</td>
                        @endforeach
                    </tr>
                @endforeach
            </tbody>
        </table>
    @endforeach

    <script>
        window.onload = () => window.print();
    </script>

</body>

</html>