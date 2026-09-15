@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
        if ($isEnableServer) {
            $subjectTeacherDashboardImgPath = $imagePathPrefix . '/subjectTeacherDashboardImg/subjectTeacher.svg';
        } else {
            $subjectTeacherDashboardImgPath = '/subjectTeacherDashboardImg/subjectTeacher.svg';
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
                                    <select class="form-select grade-select" name="class_id" onchange="document.getElementById('gradeFilterForm').submit()">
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
                                                <div class="text-white-50">{{$teacherName}}</div>
                                                <div class="fw-semibold">{{ $trc }}</div>
                                            </div>

                                            <div>
                                                <div class="text-white-50">@lang('localizationkeys.ClassOwner')</div>
                                                <div class="fw-semibold">{{ $school_classes->pluck('class_name')->implode(', ') }}</div>
                                            </div>

                                            <div>
                                                <div class="text-white-50">@lang('localizationkeys.Subject')</div>
                                                <div class="fw-semibold">{{ $getSubjects->pluck('course_name')->implode(', ') }}</div>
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
                            <img src="{{ asset($subjectTeacherDashboardImgPath) }}" class="subject-teacher-school-banner-image d-none d-md-block"alt="Students">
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
                        <div class="student-card shadow-md p-3 border-0">
                        <h5 class="fw-bold mb-3">@lang('localizationkeys.Lessonschedule')</h5>
                        @foreach($timetables as $item)
                            <div class="d-flex mb-3 p-1 rounded border-start border-{{ $item['color'] }} border-4 {{ $item['bg-color'] }}">
                                <div class="bg-{{ $item['color'] }}-100">
                                    <h6 class="fw-bold text-primary mb-1">{{ $item['grade'] }}</h6>
                                    <div class="text-muted small">
                                         {{ $item['chapter'] }}
                                    </div>
                                    <div class="text-muted small">
                                        | {{ $item['time'] }} ({{ $item['day'] }})
                                    </div>
                                </div>
                            </div>
                        @endforeach
                    </div>
                    </div>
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
            createDonut('studentsChart', 151, 201);
            createDonut('presentChart', 150, 198);
            createDonut('absentChart', 1, 3);
        })
    </script>
@endsection