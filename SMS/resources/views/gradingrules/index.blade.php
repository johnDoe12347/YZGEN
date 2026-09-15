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
                        <div class="card-header d-flex justify-content-between align-items-center">
                            <p class="fw-bold mb-0" style="font-size:20px">
                                 @lang('localizationkeys.GradingRulesList')
                            </p>
                            <a href="{{ route('grading-rules.create') }}" class="btn btn-outline-primary">
                                + @lang('localizationkeys.CreateRule')
                            </a>
                        </div>

                        <div class="card-body">
                            <form method="GET" action="{{ route('grading-rules.index') }}" class="row g-2 mb-3">
                                <div class="col-md-3">
                                    <select name="class_id" id="getcoursebyclass" class="form-select">
                                        <option value="0">@lang('localizationkeys.SelectClass')</option>
                                        @foreach($school_classes as $class)
                                            <option value="{{ $class->id }}" 
                                                {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                                {{ $class->class_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>

                                <div class="col-md-3">
                                    <select name="course_id" id="course-select" class="form-select">
                                        <option value="0">@lang('localizationkeys.SelectCourse')</option>
                                        @if(request('class_id') && request('class_id') != 0)
                                            @php
                                                $selected_class_courses = $courses->filter(function($course){
                                                    return $course->class_id == request('class_id');
                                                });
                                            @endphp
                                            @foreach($selected_class_courses as $course)
                                                <option value="{{ $course->id }}" {{ request('course_id') == $course->id ? 'selected' : '' }}>
                                                    {{ $course->course_name }}
                                                </option>
                                            @endforeach
                                        @else
                                            @foreach($courses as $course)
                                                <option value="{{ $course->id }}" {{ request('course_id') == $course->id ? 'selected' : '' }}>
                                                    {{ $course->course_name }}
                                                </option>
                                            @endforeach
                                        @endif
                                    </select>
                                </div>

                                <div class="col-md-2">
                                    <button type="submit" class="btn btn-primary w-100">@lang('localizationkeys.Search')</button>
                                </div>
                            </form>

                            <div class="table-responsive">
                                <table class="table table-bordered text-center">
                                    <thead class="table-light">
                                        <tr>
                                            <th>#</th>
                                            <th>@lang('localizationkeys.Class')</th>
                                            <th>@lang('localizationkeys.Course')</th>
                                            <th>@lang('localizationkeys.MinMark')</th>
                                            <th>@lang('localizationkeys.MaxMark')</th>
                                            <th>@lang('localizationkeys.GradePoint')</th>
                                            <th>@lang('localizationkeys.Actions')</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        @forelse($gradingRules as $index => $rule)
                                            <tr>
                                                <td>{{ $gradingRules->firstItem() + $index }}</td>
                                                <td>{{ $rule->schoolClass->class_name ?? '-' }}</td>
                                                <td>{{ $rule->courses->course_name ?? '-' }}</td>
                                                <td>{{ $rule->min_mark }}</td>
                                                <td>{{ $rule->max_mark }}</td>
                                                <td>{{ $rule->grade }}</td>
                                               <td>
                                                    <a href="{{ route('grading-rules.edit', $rule->id) }}" class="btn btn-sm btn-warning">@lang('localizationkeys.Edit')</a>
                                                    <form action="{{ route('grading-rules.destroy', $rule->id) }}" method="POST" class="d-inline-block"
                                                        onsubmit="return confirm('Are you sure to delete this rule?');">
                                                        @csrf
                                                        @method('DELETE')
                                                        <button type="submit" class="btn btn-sm btn-danger">@lang('localizationkeys.Delete')</button>
                                                    </form>
                                                </td>
                                            </tr>
                                        @empty
                                            <tr>
                                                <td colspan="7">No grading rules found.</td>
                                            </tr>
                                        @endforelse
                                    </tbody>
                                </table>

                                <div class="mt-2">
                                    {{ $gradingRules->links() }}
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>
</div>

<script>
$(document).ready(function () {
    var oldClassId = '{{ request("class_id") }}';
    var oldCourseId = '{{ request("course_id") }}';

    function loadCourses(classId, selectedCourseId = null) {
        if(classId == 0) {
            $('#course-select').html('<option value="0">Select Course</option>');
            return;
        }

        $.ajax({
            url: '{{ route("get.sections.courses.by.classId") }}',
            type: 'GET',
            data: { class_id: classId },
            success: function(response) {
                var courseDropdown = $('#course-select');
                courseDropdown.empty();
                courseDropdown.append('<option value="0">Select Course</option>');

                if(response.courses && response.courses.length > 0) {
                    $.each(response.courses, function(i, course) {
                        var selected = (course.id == selectedCourseId) ? 'selected' : '';
                        courseDropdown.append('<option value="'+course.id+'" '+selected+'>'+course.course_name+'</option>');
                    });
                }
            }
        });
    }
    if(oldClassId && oldClassId != 0) {
        loadCourses(oldClassId, oldCourseId);
    }
    $('#getcoursebyclass').change(function () {
        loadCourses($(this).val());
    });
});
</script>

@endsection