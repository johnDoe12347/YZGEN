<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8">
<title>Students-Excel</title>
<style>
table{
    border-collapse:collapse;
    width:100%;
}
th,td{
    border:1px solid #000;
    padding:6px;
}
</style>
</head>

<body>

<div style="text-align:center;font-weight:bold;">
    <div>ပညာရေးဝန်ကြီးဌာန</div>
    <div>
        {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($session_year) }}
        ပညာသင်နှစ်၊ ကျောင်းပြင်ပအလယ်တန်းပညာရေး(NFME) ကျောင်းသားစာရင်း
    </div>
</div>

<table>
<thead>
<tr>
    <th>စဉ်</th>
    <th>အမည်</th>
    <th>Level</th>
    <th>(ကျား/မ/ကိုရင်/သီလရှင်)</th>
    <th>အဘအမည်</th>
    <th>အမိအမည်</th>
    <th>မွေးသက္ကရာဇ်</th>
    <th>အသက်</th>
    <th>စာသင်စခန်းအမည်</th>
    <th>မြို့နယ်</th>
    <th>ခရိုင်</th>
    <th>တိုင်း/ပြည်နယ်</th>
    <th>ဌာန/အဖွဲ့အစည်း</th>
</tr>
</thead>

<tbody>
@foreach ($students as $index => $student)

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

<tr>
<td>{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($index + 1) }}</td>
<td>{{ $student->student_name }}</td>
<td>{{ $student->level }}</td>
<td>{{ $student->gender }}</td>
<td>{{ optional($student->parentInfo)->father_name }}</td>
<td>{{ optional($student->parentInfo)->mother_name }}</td>
<td>{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($student->dob->format('d-m-Y')) }}</td>
<td>{{ \App\Helpers\NumberHelper::ConvertNoEngToMm($ageDisplay) }}</td>
<td>{{ optional($student->schoolInfo)->school_name }}</td>
<td>{{ optional($student->township)->township_name }}</td>
<td>{{ optional($student->distinct)->distinct_name }}</td>
<td>{{ optional(optional($student->schoolInfo)->regionState)->region_state_name }}</td>
<td>{{ optional($student->schoolInfo)->school_organization }}</td>
</tr>

@endforeach
</tbody>
</table>

</body>
</html>