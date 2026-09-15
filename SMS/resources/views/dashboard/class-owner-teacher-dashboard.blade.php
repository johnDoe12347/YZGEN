@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
        if ($isEnableServer) {
            $teacherDashboardImgPath = $imagePathPrefix . '/teacherDashboardImg/teacherandstudent.svg';
            $teacherDashboardLunchImgPath = $imagePathPrefix . '/teacherDashboardImg/lunch.svg';
        } else {
            $teacherDashboardImgPath = '/teacherDashboardImg/teacherandstudent.svg';
            $teacherDashboardLunchImgPath = '/teacherDashboardImg/lunch.svg';
        }
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10 bg-white-10">
                <div class="row">
                    <div class="d-flex justify-content-between align-items-center my-3">
                        <p class="fw-semibold" style="font-size: 24px">@lang('localizationkeys.TeacherDashboard')</p>
                        <div>
                            <form method="GET" id="gradeFilterForm">
                                <div class="position-relative d-inline-block">
                                    <select class="form-select grade-select" name="class_id"
                                        onchange="document.getElementById('gradeFilterForm').submit()">
                                        @foreach($school_classes as $class)
                                            <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                                {{ $class->class_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    <i class="fa-solid fa-chevron-down select-icon"></i>
                                </div>
                            </form>
                        </div>
                    </div>
                    {{-- left side --}}
                    <div class="col-lg-9">
                        <div class="school-banner-wrapper position-relative">
                            <div class="school-banner text-white">
                                <div class="row align-items-center">
                                    <!-- LEFT CONTENT -->
                                    <div class="col-md-8">
                                        <h4 class="fw-bold mb-3">YZGen Private High School</h4>
                                        <div class="d-flex flex-wrap gap-4 small">
                                            <div>
                                                <div class="text-white-50">{{ $teacherName }}</div>
                                                <div class="fw-semibold">{{ $trc }}</div>
                                            </div>
                                            <div>
                                                <div class="text-white-50">@lang('localizationkeys.ClassOwner')</div>
                                                <div class="fw-semibold">
                                                    {{ $school_classes->pluck('class_name')->implode(', ') }}
                                                </div>
                                            </div>
                                            <div>
                                                <div class="text-white-50">@lang('localizationkeys.Subject')</div>
                                                <div class="fw-semibold">
                                                    {{ $getSubjects->pluck('course_name')->implode(', ') }}
                                                </div>
                                            </div>
                                            <div>
                                                <div class="text-white-50">@lang('localizationkeys.JoinedDate')</div>
                                                <div class="fw-semibold">{{ $joinedDate }}</div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- image -->
                            <img src="{{ asset($teacherDashboardImgPath) }}" class="school-banner-image d-none d-md-block"
                                alt="Students">
                        </div>
                        <!-- Notices and Holidays -->
                        <div class="row g-3 mt-4">
                            @php use Illuminate\Support\Str; @endphp

                            @foreach ($notices as $notice)
                                <div class="col-md-4">
                                    <a href="{{ route('notice.index') }}" class="text-decoration-none text-dark h-100 d-block">
                                        <div class="notice-card h-100">
                                            <h5 class="notice-title">
                                                {{ $notice->notice_title }}
                                            </h5>

                                            <p class="notice-text fw-bold" style="line-height: 1.5rem">
                                                {!! Str::limit(strip_tags($notice->notice), 100, '...') !!}
                                            </p>

                                            <small class="text-success">
                                                {{ $notice->schoolClass ? $notice->schoolClass->class_name : 'All Grades' }}
                                            </small>

                                            <span class="notice-time text-muted d-block mt-2">
                                                From: {{ \Carbon\Carbon::parse($notice->from_date)->format('d M Y H:i') }}
                                                To: {{ \Carbon\Carbon::parse($notice->to_date)->format('d M Y H:i') }}
                                            </span>
                                        </div>
                                    </a>
                                </div>
                            @endforeach

                            @if($holidays)
                                <div class="col-md-4">
                                    <a href="{{ route('holidays.index') }}" class="text-decoration-none text-dark h-100 d-block">
                                        <div class="notice-card h-100">
                                            <h5 class="notice-title">
                                                {{ $holidays->name }}
                                            </h5>

                                            <p class="notice-text fw-bold" style="line-height: 1.5rem">
                                                {!! Str::limit(strip_tags($holidays->note), 100, '...') !!}
                                            </p>

                                            <small class="text-success">All Grades</small>

                                            <span class="notice-time text-muted d-block mt-2">
                                                Date: {{ \Carbon\Carbon::parse($holidays->holiday_date)->format('d M Y') }}
                                            </span>
                                        </div>
                                    </a>
                                </div>
                            @endif

                            @if($notices->isEmpty() && !$holidays)
                                <div class="col-12">
                                    <div class="alert alert-info text-center">
                                        No notices or holidays found
                                    </div>
                                </div>
                            @endif
                        </div>
                    </div>
                    {{-- right side --}}
                    <div class="col-lg-3">
                        <div class="student-card p-4 border-0">
                            <div class="d-flex justify-content-between align-items-center mb-4">
                                <h5 class="fw-bold mb-0">@lang('localizationkeys.Attendance')</h5>
                               <form method="GET" action="{{ route('class-owner-teacher-dashboard') }}">
                                    <div class="date-btn-wrapper">
                                        @php
                                            $attendanceDate = request('attendance-date');
                                            try {
                                                // If the request has a value in dd/mm/yyyy format, use it
                                                $displayDate = $attendanceDate
                                                    ? \Carbon\Carbon::createFromFormat('d/m/Y', $attendanceDate)->format('d/m/Y')
                                                    : now()->format('d/m/Y'); // default today
                                            } catch (\Exception $e) {
                                                $displayDate = now()->format('d/m/Y'); // fallback today
                                            }
                                        @endphp

                                        <!-- Single input for d/m/Y with datepicker -->
                                        <input type="text" 
                                            id="attendance-date-picker" 
                                            name="attendance-date" 
                                            class="date-btn" 
                                            placeholder="dd/mm/yyyy" 
                                            autocomplete="off" 
                                            onchange="this.form.submit()"
                                            value="{{ $displayDate }}">
                                        <i class="fa-solid fa-calendar"></i>

                                        <!-- Keep class_id as hidden -->
                                        <input type="hidden" name="class_id" value="{{ request('class_id') }}">
                                    </div>
                                </form>
                            </div>
                            @php
                                $filterDate = request('attendance-date') ?? $displayDate;
                            @endphp
                            <!-- Students -->
                            <a href="{{ route('student.list') }}" class="text-decoration-none text-dark">
                            <div
                                class="d-flex justify-content-between align-items-center bg-green-light-100 rounded px-3 py-2 mb-3">
                                <div>
                                    <div class="fw-semibold" style="font-size: 12px">@lang('localizationkeys.Students')
                                    </div>
                                    <div class="text-muted" style="font-size: 12px">
                                        {{ \App\Helper\NumberHelper::formatByLocale($classOwnerStudentsCount['total']) }}
                                        @lang('localizationkeys.Total')</div>
                                </div>
                                <div style="width: 70px; height: 70px;">
                                    <canvas id="studentsChart"></canvas>
                                </div>
                            </div>
                            <!-- Present -->
                            <a href="{{ route('studentAttendance.index', ['status' => 'present','attendance-date' => $filterDate]) }}" class="text-decoration-none text-dark">
                            <div
                                class="d-flex justify-content-between align-items-center bg-green-light-100 rounded px-3 py-2 mb-3">
                                <div>
                                    <div class="fw-semibold" style="font-size: 12px">@lang('localizationkeys.Present')</div>
                                    <div class="text-muted" style="font-size: 12px">
                                        {{ \App\Helper\NumberHelper::formatByLocale($studentAttendance['present']) }}
                                        @lang('localizationkeys.Total')</div>
                                </div>
                                <div style="width: 70px; height: 70px;">
                                    <canvas id="presentChart"></canvas>
                                </div>
                            </div>
                            <!-- Absent -->
                            <a href="{{ route('studentAttendance.index', ['status' => 'absent','attendance-date' => $filterDate]) }}" class="text-decoration-none text-dark">
                            <div
                                class="d-flex justify-content-between align-items-center bg-green-light-100 rounded px-3 py-2">
                                <div>
                                    <div class="fw-semibold" style="font-size: 12px">@lang('localizationkeys.Absent')</div>
                                    <div class="text-muted" style="font-size: 12px">
                                        {{ \App\Helper\NumberHelper::formatByLocale($studentAttendance['absent']) }}
                                        @lang('localizationkeys.Total')</div>
                                </div>
                                <div style="width: 70px; height: 70px;">
                                    <canvas id="absentChart"></canvas>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                {{-- Timetable --}}
                <div class="row mt-3 table-responsive">
                    <table class=" text-center timetable-table">
                        <thead>
                            <tr>
                                <th>
                                    <div class="table-column-box bg-success text-white" style="background-color: #06C270">
                                        @lang('localizationkeys.DateAndTime')</div>
                                </th>
                                @foreach($times as $time)
                                    <th>
                                        <div class="table-column-box bg-success text-white"
                                            style="font-size: 13px; background-color: #06C270;">{{ $time }}</div>
                                    </th>
                                @endforeach
                            </tr>
                        </thead>

                        <tbody>
                            @foreach($timetable as $day => $slots)
                                <tr>
                                    <td>
                                        <div
                                            class="table-column-box align-middle text-center bg-warning fw-bold bg-success text-white">
                                            {{ ucfirst($day) }}</div>
                                    </td>
                                    @foreach($slots as $time => $slot)
                                        {{-- Break Time --}}
                                        @if($time === '11:00 AM-12:00 PM')
                                            @if($loop->parent->first)
                                                <td class="bg-light text-center align-middle" rowspan="{{ count($timetable) }}">
                                                    <img src="{{ asset($teacherDashboardLunchImgPath) }}" alt="Lunch Break">
                                                </td>
                                            @endif
                                        @elseif($slot === null)
                                            <td></td>
                                            {{-- Normal Class --}}
                                        @else
                                            <td>
                                                <div class="subject-box">
                                                    <strong>{{ $slot->course->course_name }}</strong>
                                                    <div class="teacher">
                                                        Tr- {{ $slot->teacher->first_name ?? 'N/A' }}
                                                    </div>
                                                </div>
                                            </td>
                                        @endif

                                    @endforeach
                                </tr>
                            @endforeach
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            // Attendance Donut 
            function createDonut(id, male, female) {
                const ctx = document.getElementById(id);
                if (!ctx) return;

                new Chart(ctx, {
                    type: 'doughnut',
                    data: {
                        labels: ['Male', 'Female'],
                        datasets: [{
                            data: [male, female],
                            backgroundColor: ['#FACC15', '#14B8A6'],
                            borderWidth: 3,
                            borderColor: '#fff'
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        cutout: '75%',
                        plugins: {
                            legend: { display: false }
                        }
                    },
                    plugins: [{
                        id: 'centerText',
                        afterDraw(chart) {
                            const { ctx } = chart;
                            const center = chart.getDatasetMeta(0).data[0];

                            ctx.save();
                            ctx.textAlign = 'center';
                            ctx.font = '9px sans-serif';

                            ctx.fillStyle = '#FACC15';
                            ctx.fillText(`Male-${male}`, center.x, center.y - 3);

                            ctx.fillStyle = '#14B8A6';
                            ctx.fillText(`Female-${female}`, center.x, center.y + 10);
                            ctx.restore();
                        }
                    }]
                });
            }
            // Call attendance charts HERE (same DOMContentLoaded)
            createDonut('studentsChart', {{ $classOwnerStudentsCount['male'] }}, {{ $classOwnerStudentsCount['female'] }});
            createDonut('presentChart', {{$studentAttendance['present_male']}}, {{$studentAttendance['present_female']}});
            createDonut('absentChart', {{$studentAttendance['absent_male']}}, {{$studentAttendance['absent_female']}});
        })
        $(function() {
            flatpickr("#attendance-date-picker", {
            enableTime: false,
            dateFormat: "d/m/Y"
            });
        });
    </script>
@endsection