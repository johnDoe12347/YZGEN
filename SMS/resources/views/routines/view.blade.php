@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
    if ($isEnableServer) {
        $adminTimetableLunchImgPath = $imagePathPrefix . '/teacherDashboardImg/lunch.svg';
    } else {
        $adminTimetableLunchImgPath = '/teacherDashboardImg/lunch.svg';
    }
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col">
                        <p class=" my-3 fw-bold" style="font-size: 20px">
                            @lang('localizationkeys.AllClassTimetable')
                        </p>
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <form class="row align-items-center" id="filterForm" action="{{ route('routine.view') }}"
                                method="GET">
                                <div class="col-lg-3 col-md-4 mb-2 mb-md-0">
                                    <select onchange="$('#filterForm').submit()" class="form-select" name="class_id"
                                        id="inputAssignToClass" required>
                                        @isset($classes)
                                            @foreach ($classes as $school_class)
                                                <option value="{{ $school_class->id }}" {{ $school_class->id == request('class_id') ? 'selected' : '' }}>
                                                    {{ $school_class->class_name }}
                                                </option>
                                            @endforeach
                                        @endisset
                                    </select>
                                </div>
                                <div class="col d-flex justify-content-end">
                                    <a href="{{ route('routine.create') }}" class="btn btn-outline-primary btn px-4">
                                        @lang('localizationkeys.AddNew')
                                    </a>
                                    <a href="{{ route('routine.list') }}" class="btn btn-outline-primary btn px-4 ms-3">
                                        @lang('localizationkeys.ViewList')
                                    </a>
                                </div>
                            </form>
                            @include('session-messages')
                            <div class="row mt-3 table-responsive">
                                <table class=" text-center timetable-table" style="overflow: auto">
                                    <thead>
                                        <tr>
                                            <th>
                                                <div class="table-column-box text-white" style="background-color: #06C270">
                                                    @lang('localizationkeys.DateAndTime')
                                                </div>
                                            </th>
                                            @foreach($times as $time)
                                                <th>
                                                    <div class="table-column-box text-white"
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
                                                        {{ ucfirst($day) }}
                                                    </div>
                                                </td>
                                                @foreach($slots as $time => $slot)
                                                    {{-- Break Time --}}
                                                    @if($time === '11:00 AM-12:00 PM')
                                                        @if($loop->parent->first)
                                                            <td class="bg-light text-center align-middle" rowspan="{{ count($timetable) }}">
                                                                <img src="{{ asset($adminTimetableLunchImgPath) }}" alt="Lunch Break">
                                                            </td>
                                                        @endif
                                                    @elseif($slot === null)
                                                        <td></td>
                                                        {{-- Normal Class --}}
                                                    @else
                                                        <td>
                                                            <div
                                                                class="subject-box d-flex justify-content-center align-items-center flex-column">
                                                                <strong>{{ $slot->course->course_name }}</strong>
                                                                <div class="teacher px-2 py-1"
                                                                    style="background-color: #154AB8; border-radius: 10px;width:fit-content;">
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

                            {{-- {{ $routines->links() }} --}}
                            {{--
                        </div> --}}
                        @include('layouts.footer')
                    </div>
                </div>
            </div>
        </div>
    </div>
    </div>

    <script>
        $(document).ready(function () {
            $('#inputAssignToClass').change(function () {
                var classId = $(this).val();

                var url = '{{ route("get.sections.courses.by.classId", "classId") }}';
                url = url.replace('classId', classId);

                $.ajax({
                    url: url,
                    type: 'GET',
                    dataType: 'json',
                    success: function (response) {
                        if (response.courses) {
                            var coursesDropdown = $('#course-select');
                            coursesDropdown.empty();
                            coursesDropdown.append($('<option>').text('select course').attr('value', 0));
                            response.courses.forEach(function (course) {
                                coursesDropdown.append($('<option>').text(course.course_name).attr('value', course.id));
                            });

                            $('#filterForm').submit();
                        }
                    }
                });
            });
            $('#course-select').change(function () {
                $('#filterForm').submit();
            });
        });
    </script>
@endsection