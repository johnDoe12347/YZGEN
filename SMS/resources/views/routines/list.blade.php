@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4 pe-4">
                        <div>
                            <p class="display-6 my-2 fw-bold" style="font-size: 26px">
                                <i class="bi bi-list"></i> @lang('localizationkeys.AllClassTimetable')
                            </p>

                            <div class="my-3">
                                <form class="row align-items-center" id="filterForm" action="{{ route('routine.list') }}"
                                    method="GET">
                                    <div class="col-3">
                                        <select onchange="$('#filterForm').submit()" class="form-select" name="class_id"
                                            id="inputAssignToClass" required>
                                            @isset($classes)
                                                <option value="0" {{ request('class_id') == 0 ? 'selected' : '' }} selected>
                                                    @lang('localizationkeys.AllClasses')
                                                </option>
                                                @foreach ($classes as $school_class)
                                                    <option value="{{ $school_class->id }}" {{ $school_class->id == request('class_id') ? 'selected' : '' }}>
                                                        {{ $school_class->class_name }}
                                                    </option>
                                                @endforeach
                                            @endisset
                                        </select>
                                    </div>
                                    <div class="col-3">
                                        <select onchange="$('#filterForm').submit()" class="form-select" name="course_id"
                                            id="course-select">
                                            <option value="0" {{ request('course_id') == 0 ? 'selected' : '' }}>
                                                @lang('localizationkeys.SelectSubject')
                                            </option>
                                            @isset($courses)
                                                @foreach ($courses as $course)
                                                    <option value="{{ $course->id }}" {{ $course->id == request('course_id') ? 'selected' : '' }}>
                                                        {{ $course->course_name }}
                                                    </option>
                                                @endforeach
                                            @endisset
                                        </select>
                                    </div>
                                    <div class="col d-flex justify-content-end">
                                        <a href="{{ route('routine.create') }}" class="btn btn-outline-primary btn px-4">
                                            @lang('localizationkeys.AddNew')
                                        </a>
                                        <a href="{{ route('routine.view') }}" class="btn btn-outline-primary btn px-4 ms-3">
                                            @lang('localizationkeys.ViewTimetable')
                                        </a>
                                    </div>
                                </form>
                            </div>
                        </div>

                        @include('session-messages')

                        <div class="row">
                            <div class="col-md-12 mb-4">
                                <div class="p-3 border bg-light shadow-sm">
                                    <div style="max-height: 500px; overflow-y: auto;">
                                        <table class="table table-bordered table-striped align-middle mb-0">
                                            <thead class="bg-white" style="position: sticky; top: 0; z-index: 2;">
                                                <tr>
                                                    <th>#</th>
                                                    <th>@lang('localizationkeys.Subjects')</th>
                                                    <th>@lang('localizationkeys.Class')</th>
                                                    <th>@lang('localizationkeys.Section')</th>
                                                    <th>@lang('localizationkeys.Weekday')</th>
                                                    <th>@lang('localizationkeys.StartDate')</th>
                                                    <th>@lang('localizationkeys.EndDate')</th>
                                                    <th>@lang('localizationkeys.Actions')</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                @forelse($routines as $index => $routine)
                                                    <tr>
                                                        <td>{{ $index + 1 }}</td>
                                                        <td>{{ $routine->course->course_name ?? '-' }}</td>
                                                        <td>{{ $routine->schoolClass->class_name ?? '-' }}</td>
                                                        <td>{{ $routine->section->section_name ?? '-' }}</td>
                                                        <td>
                                                            @php
                                                                $weekdays = [
                                                                    1 => 'Monday',
                                                                    2 => 'Tuesday',
                                                                    3 => 'Wednesday',
                                                                    4 => 'Thursday',
                                                                    5 => 'Friday',
                                                                    6 => 'Saturday',
                                                                    7 => 'Sunday'
                                                                ];
                                                            @endphp
                                                            {{ $weekdays[$routine->weekday] ?? '-' }}
                                                        </td>
                                                        <td>{{ date('h:i A', strtotime($routine->start)) }}</td>
                                                        <td>{{ date('h:i A', strtotime($routine->end)) }}</td>
                                                        <td>
                                                            <a href="{{ route('routine.edit', $routine->id) }}"
                                                                class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                                            <form action="{{ route('routine.destroy', $routine->id) }}"
                                                                method="POST" style="display:inline-block;">
                                                                @csrf
                                                                @method('DELETE')
                                                                <button type="submit" class="btn btn-sm btn-outline-danger"
                                                                    onclick="return confirm('Are you sure you want to delete this routine?')">
                                                                    @lang('localizationkeys.Delete')
                                                                </button>
                                                            </form>
                                                        </td>
                                                    </tr>
                                                @empty
                                                    <tr>
                                                        <td colspan="8" class="text-center text-muted">
                                                            @lang('localizationkeys.NoDataFound')
                                                        </td>
                                                    </tr>
                                                @endforelse
                                            </tbody>
                                        </table>
                                        {{$routines->links()}}
                                    </div>
                                </div>
                            </div>
                        </div>

                        @include('layouts.footer')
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