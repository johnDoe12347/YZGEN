@extends('layouts.app')
@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')

        <div class="col-lg-10">
            <div class="row pt-4">
                <div class="col mt-3">
                    @include('session-messages')

                    <div class="card shadow-sm">
                        <div class="card-header">
                            <p class="fw-bold" style="font-size:20px">
                                    @lang('localizationkeys.EditGradingRule')
                            </p>
                        </div>

                        <div class="card-body">
                            <form action="{{ route('grading-rules.update', $gradingRule->id) }}" method="POST">
                                @csrf
                                @method('PUT')

                                {{-- Class --}}
                                <div class="mb-3">
                                    <label class="form-label">@lang('localizationkeys.Class') <span class="text-danger">*</span></label>
                                    <select class="form-select" name="class_id" id="class-select" required>
                                        <option value="" disabled>@lang('localizationkeys.SelectClass')</option>
                                        @foreach ($school_classes as $school_class)
                                            <option value="{{ $school_class->id }}" {{ $gradingRule->class_id == $school_class->id ? 'selected' : '' }}>
                                                {{ $school_class->class_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>

                                {{-- Grade Table --}}
                                <div class="mb-4">
                                    <label class="form-label fw-bold">@lang('localizationkeys.GradeSetup')</label>

                                    <div class="table-responsive">
                                        <table class="table table-bordered text-center">
                                            <thead class="table-light">
                                                <tr>
                                                    <th>@lang('localizationkeys.Course')</th>
                                                    <th>@lang('localizationkeys.MinMark')</th>
                                                    <th>@lang('localizationkeys.MaxMark')</th>
                                                    <th>@lang('localizationkeys.GradePoint')</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <select name="course_id" class="form-select course-select" required>
                                                            <option value="">@lang('localizationkeys.SelectCourse')</option>
                                                            @foreach ($courses as $course)
                                                                <option value="{{ $course->id }}" {{ $gradingRule->course_id == $course->id ? 'selected' : '' }}>
                                                                    {{ $course->course_name }}
                                                                </option>
                                                            @endforeach
                                                        </select>
                                                    </td>

                                                    <td>
                                                        <input type="number" name="min_mark" class="form-control" value="{{ $gradingRule->min_mark }}" required>
                                                    </td>

                                                    <td>
                                                        <input type="number" name="max_mark" class="form-control" value="{{ $gradingRule->max_mark }}" required>
                                                    </td>

                                                    <td>
                                                        <input type="text" name="grade" class="form-control" value="{{ $gradingRule->grade }}" required>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>

                                    <div class="mt-3">
                                        <button type="submit" class="btn btn-outline-success">@lang('localizationkeys.UpdateRule')</button>
                                        <a href="{{ route('grading-rules.index') }}" class="btn btn-outline-danger ms-2">@lang('localizationkeys.Cancel')</a>
                                    </div>
                                </div>
                            </form>

                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>
</div>

<script>
$('#class-select').on('change', function () {
    let classId = $(this).val();

    $.ajax({
        url: '{{ route("get.sections.courses.by.classId") }}',
        type: 'GET',
        data: { class_id: classId },
        dataType: 'json',
        success: function(response) {
            let courses = response.courses ?? [];
            let options = '<option value="">Select Course</option>';
            courses.forEach(function(course) {
                options += `<option value="${course.id}">${course.course_name}</option>`;
            });
            $('.course-select').html(options);
        }
    });
});
</script>

@endsection
