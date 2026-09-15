<!DOCTYPE html>
<html>

<head>
    <meta charset="utf-8">
    <title>
        {{ $school_classes->schoolClass->class_name ?? 'Grade' }}-{{ $school_classes->id_card_number ?? '-'  }}-QuarterlyCPR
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
    <h3>ဘက်စုံပညာအရည်အချင်းမှတ်တမ်း</h3>
    <h3>(Quarterly Comprehensive Personal Record - QCPR)</h3>
    <h3>အခြေခံပညာအလယ်တန်းဆင့်(Lower Secondary Level)</h3>
    <div style="display: flex;justify-content:space-between; align-items: center;">
        <p>အမည်- {{ $student->first_name ?? '-' }}</p>
        <p>အတန်း- {{ $school_classes->schoolClass->class_name ?? '-' }}</p>
        <p>ကျောင်း- TOP ONE (က.ပ.က)</p>
    </div>
    <div style="overflow-x: auto;">
        <table>
            <thead>
                <tr>
                    <th>ဘာသာရပ်</th>
                    @foreach ($chapterEndTypes as $item)
                        <th>{{ $item->chapter_end_name }}</th>
                    @endforeach
                    <th>ပျမ်းမျှအဆင့်</th>
                </tr>
            </thead>
            <tbody>
                    @foreach ($quarlyCprs as $courseId => $records)
                        @php 
                            $course = $records->first()->course;
                            $overallGrade = $records->first()->overall_grade_average ?? '-';
                        @endphp
                        <tr>
                            <td>{{ $course->course_name }}</td>
                             @foreach ($chapterEndTypes as $type)
                            @php $record = $records->firstWhere('chapter_end_type_id', $type->id); @endphp
                            <td>
                                @if($record)
                                    {{ $record->grade }}
                                    @if(request()->query('show_marks', 0) && $record->marks !== null)
                                    /{{ $record->marks }}
                                    @endif
                                @else
                                    -
                                @endif
                            </td>
                        @endforeach
                            <td>{{ $overallGrade }}</td>
                        </tr>
                    @endforeach
                    <tr>
                        <td class="fw-bold">ကျောင်းခေါ်ကြိမ် (%ဖြင့် ဖော်ပြရန်)</td>
                        @foreach ($chapterEndTypes as $type)
                            <td>{{ $attendancePercentages[$type->id] ?? 0 }}%</td>
                        @endforeach
                        <td></td> 
                    </tr>
                    <tr>
                        <td class="fw-bold">အတန်းပိုင်ဆရာမ၏လက်မှတ်<br>အမည်</td>
                        @foreach ($chapterEndTypes as $type)
                            <td>---------</td>
                        @endforeach
                        <td></td>
                    </tr>
                    <tr>
                        <td class="fw-bold">ကျောင်းအုပ်ကြီး၏လက်မှတ်<br>အမည်</td>
                        @foreach ($chapterEndTypes as $type)
                            <td>---------</td>
                        @endforeach
                        <td></td>
                    </tr>
                    <tr>
                        <td class="fw-bold">အုပ်ထိန်းသူ၏လက်မှတ်<br>အမည်</td>
                        @foreach ($chapterEndTypes as $type)
                            <td>---------</td>
                        @endforeach
                        <td></td>
                    </tr>
                </tbody>

        </table>
    </div>
    <script>
        window.onload = () => window.print();
    </script>
</body>

</html>