@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <h1 class="display-6 my-3 fw-bold" style="font-size: 20px;"><i class="bi bi-file-plus"></i>
                            @lang('localizationkeys.CreateExam')</h1>
                        @include('session-messages')
                        <div class="row">
                            <div class="col-lg-5 mb-4">
                                <div class="p-3 border bg-light shadow-sm">
                                    <form action="{{route('exam.store')}}" method="POST">
                                        @csrf
                                        <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                                        <div>
                                            <p>@lang('localizationkeys.SelectSemester'):<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></p>
                                            <select class="form-select" name="semester_id">
                                                @isset($semesters)
                                                    <option selected disabled>@lang('localizationkeys.SemesterPlaceholder')
                                                    </option>
                                                    @foreach ($semesters as $semester)
                                                        <option value="{{ $semester->id }}" {{ old('semester_id') == $semester->id ? 'selected' : '' }}>
                                                            {{ $semester->semester_name }}
                                                        </option>
                                                    @endforeach
                                                @endisset
                                            </select>
                                        </div>
                                        <div>
                                            <p class="mt-2">@lang('localizationkeys.SelectClass'):<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></p>
                                            <select class="form-select" name="class_id" id="getcoursebyclass">
                                                @isset($classes)
                                                    <option selected disabled>@lang('localizationkeys.ClassPlaceholder')
                                                    </option>
                                                    @foreach ($classes as $school_class)
                                                        <option value="{{ $school_class->id }}" {{ old('class_id') == $school_class->id ? 'selected' : '' }}>
                                                            {{ $school_class->class_name }}
                                                        </option>
                                                    @endforeach
                                                @endisset
                                            </select>
                                        </div>

                                        <div class="mt-2">
                                            <p>@lang('localizationkeys.SubjectPlaceholder'):<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                                            <select class="form-select" id="course-select" name="course_id">
                                                @if(old('class_id') && old('course_id'))
                                                    @php
                                                        $oldCourses = \App\Models\Course::where('class_id', old('class_id'))->get();
                                                    @endphp
                                                    <option disabled>@lang('localizationkeys.CoursePlaceholder')</option>
                                                    @foreach($oldCourses as $course)
                                                        <option value="{{ $course->id }}" {{ old('course_id') == $course->id ? 'selected' : '' }}>
                                                            {{ $course->course_name }}
                                                        </option>
                                                    @endforeach
                                                @else
                                                    <option disabled selected>@lang('localizationkeys.PleaseSelectACourse')</option>
                                                @endif
                                            </select>
                                            @error('course_id')
                                                <span class="text-danger">{{ $message }}</span>
                                            @enderror
                                        </div>

                                        <div class="mt-2">
                                            <p>@lang('localizationkeys.ExamName'):<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                                            <select class="form-select" name="exam_name" id="exam-name-select">
                                                <option disabled {{ old('exam_name') ? '' : 'selected' }}>@lang('localizationkeys.ExamPlaceholder')</option>
                                                @foreach ($exam_name as $exam)
                                                    <option value="{{ $exam->chapter_end_name }}" data-id="{{ $exam->id }}"
                                                        {{ old('exam_name') == $exam->chapter_end_name ? 'selected' : '' }}>
                                                        {{ $exam->chapter_end_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            <input type="hidden" name="chapter_end_type_id" id="chapter-end-type-id" value="{{ old('chapter_end_type_id') }}">
                                            @error('exam_name')
                                                <span class="text-danger">{{ $message }}</span>
                                            @enderror
                                            @error('chapter_end_type_id')
                                                <span class="text-danger">{{ $message }}</span>
                                            @enderror
                                        </div>

                                        <div class="mt-2">
                                            <label for="inputStarts"
                                                class="form-label">@lang('localizationkeys.StartDate')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="form-control" id="inputStarts" name="start_date" placeholder="Starts (dd-mm-yyyy)" value="{{ old('start_date') }}">
                                        </div>
                                        <div class="mt-2">
                                            <label for="inputEnds"
                                                class="form-label">@lang('localizationkeys.EndDate')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="form-control" id="inputEnds" name="end_date" placeholder="Ends (dd-mm-yyyy)" value="{{ old('end_date') }}">
                                        </div>
                                        <button type="submit" class="mt-3 btn btn-sm btn-outline-primary"><iclass="bi bi-check2"></i> @lang('localizationkeys.Create')</button>
                                            <a href="{{ route('exam.list') }}">
                                                <button type="button" class="mt-3 btn btn-sm btn-outline-danger">
                                                     @lang('localizationkeys.Cancel')
                                                </button>
                                            </a>
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
   <script>
$(document).ready(function () {
    // Old input values
    var oldClassId = '{{ old("class_id") }}';
    var oldCourseId = '{{ old("course_id") }}';
    var oldExamName = '{{ old("exam_name") }}';
    var oldChapterEndType = '{{ old("chapter_end_type_id") }}';
    // Load courses function
    function loadCourses(classId, selectedCourseId = null) {
        var url = '{{ route("get.sections.courses.by.classId") }}';
        $.ajax({
            url: url,
            type: 'GET',
            data: { class_id: classId },
            dataType: 'json',
            success: function(response) {
                var courseDropdown = $('#course-select');
                courseDropdown.empty();
                courseDropdown.append($('<option>').text('Please select a course').attr('value', 0));

                if(response.courses) {
                    response.courses.forEach(function(course) {
                        var selected = (course.id == selectedCourseId) ? true : false;
                        courseDropdown.append(
                            $('<option>').text(course.course_name)
                                        .attr('value', course.id)
                                        .prop('selected', selected)
                        );
                    });
                }
            }
        });
    }

    if(oldClassId) {
        loadCourses(oldClassId, oldCourseId);
    }

    $('#getcoursebyclass').change(function () {
        var classId = $(this).val();
        loadCourses(classId);
    });

    // Flatpickr
    flatpickr("#inputStarts", {
        enableTime: true,
        dateFormat: "d-m-Y h:i K",
        time_24hr: false,
        defaultDate: '{{ old("start_date") }}'
    });

    flatpickr("#inputEnds", {
        enableTime: true,
        dateFormat: "d-m-Y h:i K",
        time_24hr: false,
        defaultDate: '{{ old("end_date") }}'
    });

    $('#exam-name-select').change(function () {
        var selectedId = $(this).find(':selected').data('id');
        $('#chapter-end-type-id').val(selectedId);
    });

    if(oldExamName) {
        $('#exam-name-select').val(oldExamName);
        $('#chapter-end-type-id').val(oldChapterEndType);
    }

});
</script>
@endsection