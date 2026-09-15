@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="container py-4">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <p class="fw-bold" style="font-size: 26px"><i
                                class="bi bi-pencil-square pe-2"></i>@lang('localizationkeys.EditClassTimetable')</p>
                        <a href="{{ route('routine.list') }}" class="btn btn-outline-primary btn">
                            @lang('localizationkeys.ViewAll')
                        </a>
                    </div>

                    @include('session-messages')

                    <div class="card shadow-sm">
                        <div class="card-body p-4">
                            <form method="POST" action="{{ route('routine.update', $routine->id) }}">
                                @csrf
                                @method('PUT')

                                <input type="hidden" name="session_id" value="{{ $routine->session_id }}">
                                <input type="hidden" name="section_id" value="{{ $routine->section_id ?? 1 }}">

                                <div class="row mb-3">
                                    <div class="col-md-6">
                                        <label class="form-label">@lang('localizationkeys.Class') <sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select" name="class_id" id="inputAssignToClass" required>
                                            <option disabled selected hidden>@lang('localizationkeys.SelectClass')</option>
                                            @foreach ($classes as $school_class)
                                                <option value="{{ $school_class->id }}" {{ $routine->class_id == $school_class->id ? 'selected' : '' }}>
                                                    {{ $school_class->class_name }}
                                                </option>
                                            @endforeach
                                        </select>
                                    </div>
                                    <div class="col-md-6 mb-3">
                                        <label class="form-label">@lang('localizationkeys.SelectTeacher') <sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select text-black" name="teacher_id" id="teacher-select"
                                            required>
                                            <option value="">@lang('localizationkeys.ChooseTeacher')</option>
                                            @if ($routine->teacher)
                                                <option value="{{ $routine->teacher_id }}" selected>
                                                    {{ $routine->teacher->first_name }}
                                                </option>
                                            @endif
                                        </select>
                                    </div>
                                </div>

                                <div class="row mb-3">
                                    <div class="col-md-6 mb-3">
                                        <label class="form-label">@lang('localizationkeys.SelectSubject') <sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select" name="course_id" id="course-select" required>
                                            {{-- <option value="">@lang('localizationkeys.ChooseSubject')</option>
                                            @foreach ($courses as $course)
                                            <option value="{{ $course->id }}" {{ $routine->course_id == $course->id ?
                                                'selected' : '' }}>
                                                {{ $course->course_name }}
                                            </option>
                                            @endforeach --}}
                                        </select>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">@lang('localizationkeys.Weekday') <sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select" name="weekday" required>
                                            <option value="1" {{ $routine->weekday == 1 ? 'selected' : '' }}>
                                                @lang('localizationkeys.Monday')
                                            </option>
                                            <option value="2" {{ $routine->weekday == 2 ? 'selected' : '' }}>
                                                @lang('localizationkeys.Tuesday')
                                            </option>
                                            <option value="3" {{ $routine->weekday == 3 ? 'selected' : '' }}>
                                                @lang('localizationkeys.Wednesday')
                                            </option>
                                            <option value="4" {{ $routine->weekday == 4 ? 'selected' : '' }}>
                                                @lang('localizationkeys.Thursday')
                                            </option>
                                            <option value="5" {{ $routine->weekday == 5 ? 'selected' : '' }}>
                                                @lang('localizationkeys.Friday')
                                            </option>
                                            <option value="6" {{ $routine->weekday == 6 ? 'selected' : '' }}>
                                                @lang('localizationkeys.Saturday')
                                            </option>
                                            <option value="7" {{ $routine->weekday == 7 ? 'selected' : '' }}>
                                                @lang('localizationkeys.Sunday')
                                            </option>
                                        </select>
                                        {{-- <select class="form-select" name="weekday" required>
                                            @foreach ([
                                            1 => 'Monday',
                                            2 => 'Tuesday',
                                            3 => 'Wednesday',
                                            4 => 'Thursday',
                                            5 => 'Friday',
                                            6 => 'Saturday',
                                            7 => 'Sunday'
                                            ] as $num => $day)
                                            <option value="{{ $num }}" {{ $routine->weekday == $num ? 'selected' : '' }}>{{
                                                $day }}</option>
                                            @endforeach
                                        </select> --}}
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">@lang('localizationkeys.StartDate') <sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="time" class="form-control" name="start" value="{{ $routine->start }}"
                                            required>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">@lang('localizationkeys.EndDate') <sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="time" class="form-control" name="end" value="{{ $routine->end }}"
                                            required>
                                    </div>
                                </div>
                                <div class="d-flex justify-content-end gap-2 mt-4">
                                    <button type="submit" class="btn btn-outline-primary">
                                        @lang('localizationkeys.Update')
                                    </button>
                                    <a href="{{ route('routine.list') }}" class="btn btn-outline-danger">
                                        @lang('localizationkeys.Cancel')
                                    </a>
                                </div>
                            </form>
                        </div>
                    </div>

                    @include('layouts.footer')
                </div>
            </div>
        </div>
    </div>
    <script>
        $(document).ready(function () {
            function loadClassRelatedData(classId, selectedCourseId = null, selectedTeacherId = null) {
                var url = '{{ route("get.sections.courses.teachers.by.classId") }}';

                $.ajax({
                    url: url,
                    type: 'GET',
                    data: { class_id: classId },
                    dataType: 'json',
                    success: function (response) {

                        // Courses
                        var courseDropdown = $('#course-select');
                        courseDropdown.empty().append(
                            $('<option>').text('Choose subject/course').val('')
                        );

                        if (response.courses) {
                            response.courses.forEach(function (course) {
                                let option = $('<option>')
                                    .text(course.course_name)
                                    .val(course.id);

                                if (course.id == selectedCourseId) {
                                    option.attr('selected', true);
                                }

                                courseDropdown.append(option);
                            });
                        }

                        // Teachers
                        var teacherDropdown = $('#teacher-select');
                        teacherDropdown.empty().append(
                            $('<option>').text('Choose teacher').val('')
                        );

                        if (response.teachers) {
                            response.teachers.forEach(function (teacher) {
                                let option = $('<option>')
                                    .text(teacher.first_name)
                                    .val(teacher.id);

                                if (teacher.id == selectedTeacherId) {
                                    option.attr('selected', true);
                                }

                                teacherDropdown.append(option);
                            });
                        }
                    }
                });
            }

            // On class change
            $('#inputAssignToClass').change(function () {
                loadClassRelatedData($(this).val());
            });

            let initialClassId = $('#inputAssignToClass').val();
            if (initialClassId) {
                loadClassRelatedData(
                    initialClassId,
                    '{{ $routine->course_id }}',
                    '{{ $routine->teacher_id }}'
                );
            }
        });
    </script>

@endsection