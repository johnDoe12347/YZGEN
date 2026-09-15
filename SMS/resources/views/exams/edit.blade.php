@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <h1 class="display-6 my-3 fw-bold" style="font-size: 20px;"><i class="bi bi-pencil-square"></i>
                            @lang('localizationkeys.EditExam')</h1>
                        @include('session-messages')
                        <div class="row">
                            <div class="col-md-5 mb-4">
                                <div class="p-3 border bg-light shadow-sm">
                                    <form action="{{ route('exam.update', $exam->id) }}" method="POST">
                                        @csrf
                                        @method('PUT')
                                        <input type="hidden" name="session_id" value="{{ $exam->session_id }}">
                                        <div>
                                            <p class="mt-2">@lang('localizationkeys.SelectClass'):<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></p>
                                            <select class="form-select" name="class_id" id="getcoursebyclass">
                                                @foreach ($classes as $school_class)
                                                    <option value="{{ $school_class->id }}" {{ $school_class->id == $exam->class_id ? 'selected' : '' }}>
                                                        {{ $school_class->class_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                        </div>
                                        <div>
                                            <p class="mt-2">@lang('localizationkeys.SelectSubject'):<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></p>
                                            <select class="form-select" id="course-select" name="course_id">
                                                <option value="{{ $exam->course->id }}" selected>
                                                    {{ $exam->course->course_name }}
                                                </option>
                                            </select>
                                        </div>
                                        <div class="mt-2">
                                            <p>@lang('localizationkeys.ExamName')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></p>
                                            <input type="text" class="form-control" name="exam_name"
                                                value="{{ $exam->exam_name }}">
                                        </div>
                                        <div class="mt-2">
                                            <label for="inputStarts"
                                                class="form-label">@lang('localizationkeys.StartDate')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="form-control" id="inputStarts" name="start_date"
                                                value="{{ old('start_date', \Carbon\Carbon::parse($exam->start_date)->format('d-m-Y g:i A')) }}">
                                        </div>
                                        <div class="mt-2">
                                            <label for="inputEnds"
                                                class="form-label">@lang('localizationkeys.EndDate')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="form-control" id="inputEnds"  name="end_date"
                                                value="{{ old('end_date', \Carbon\Carbon::parse($exam->end_date)->format('d-m-Y g:i A')) }}">
                                        </div>
                                        <button type="submit" class="mt-3 btn btn-outline-primary">
                                             @lang('localizationkeys.Update')
                                        </button>
                                         <a href="{{ route('exam.list') }}">
                                        <button type="button"  class=" mt-3 btn btn-outline-danger">
                                        @lang('localizationkeys.Cancel')
                                     </button>
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    <script>
        $(document).ready(function () {
            function loadCourses(classId, selectedCourseId = null) {
                var url = '{{ route("get.sections.courses.by.classId") }}';

                $.ajax({
                    url: url,
                    type: 'GET',
                    data: { class_id: classId },
                    dataType: 'json',
                    success: function (response) {
                        if (response.courses) {
                            var courseDropdown = $('#course-select');
                            courseDropdown.empty();
                            courseDropdown.append($('<option>').text('Please select a course').attr('value', 0));
                            response.courses.forEach(function (course) {
                                var option = $('<option>')
                                    .text(course.course_name)
                                    .attr('value', course.id);

                                if (selectedCourseId && selectedCourseId == course.id) {
                                    option.attr('selected', true);
                                }
                                courseDropdown.append(option);
                            });
                        }
                    }
                });
            }

            // On class change
            $('#getcoursebyclass').change(function () {
                var classId = $(this).val();
                loadCourses(classId);
            });

            // On page load: load all courses for current class (for edit)
            let preselectedClassId = $('#getcoursebyclass').val();
            let selectedCourseId = '{{ $exam->course_id ?? '' }}';
            if (preselectedClassId) {
                loadCourses(preselectedClassId, selectedCourseId);
            }
            // Flatpickr
           flatpickr("#inputStarts", {
                enableTime: true,
                dateFormat: "d-m-Y h:i K",
                time_24hr: false,
                defaultDate: $('#inputStarts').val()  // Prefill from value attribute
            });

            flatpickr("#inputEnds", {
                enableTime: true,
                dateFormat: "d-m-Y h:i K",
                time_24hr: false,
                defaultDate: $('#inputEnds').val()
            });

        });
    </script>
@endsection