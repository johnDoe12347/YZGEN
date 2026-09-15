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
                                    @lang('localizationkeys.CreateGradingRule')
                                </p>
                            </div>

                            <div class="card-body">
                                <form action="{{ route('grading-rules.store') }}" method="POST">
                                    @csrf
                                    {{-- Class --}}
                                    <div class="mb-3">
                                        <label class="form-label">
                                            @lang('localizationkeys.Class') <span class="text-danger">*</span>
                                        </label>
                                        <select class="form-select" name="class_id" id="class-select" required>
                                            <option value="" disabled selected>
                                                @lang('localizationkeys.SelectClass')
                                            </option>
                                            @foreach ($school_classes as $school_class)
                                                <option value="{{ $school_class->id }}">
                                                    {{ $school_class->class_name }}
                                                </option>
                                            @endforeach
                                        </select>
                                    </div>

                                    {{-- Course Grade Setup Groups --}}
                                    <div class="mb-4">
                                        <label class="form-label fw-bold">
                                            @lang('localizationkeys.GradeSetup')
                                        </label>

                                        <div id="courseGroupsContainer">
                                            {{-- Group tables per course will be appended here dynamically --}}
                                        </div>

                                        <div class="mt-3">
                                            <button type="submit" class="btn btn-outline-success">
                                                @lang('localizationkeys.SaveRules')
                                            </button>

                                            <a href="{{ route('grading-rules.index') }}"
                                                class="btn btn-outline-danger ms-2">
                                                @lang('localizationkeys.Cancel')
                                            </a>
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
        let gradeIndex = 0;
        let loadedCourses = [];

        $('#class-select').on('change', function () {
            let classId = $(this).val();

            // if ($('#courseGroupsContainer').children().length > 0) {
            //     if (!confirm('Changing class will reload the grade setup. Continue?')) {
            //         return;
            //     }
            // }

            $('#courseGroupsContainer').empty();
            gradeIndex = 0;
            loadedCourses = [];

            if (!classId) return;

            $.ajax({
                url: '{{ route("get.courses.and.rules.by.class") }}',
                type: 'GET',
                data: { class_id: classId },
                dataType: 'json',
                success: function (response) {
                    loadedCourses = response.courses ?? [];
                    let existingRules = response.existing_rules ?? [];
                    $('#courseGroupsContainer').empty();
                    // Check if courses are empty first
                    if (loadedCourses.length === 0) {
                        const emptyStateHtml = `
                <div class="alert alert-warning mb-0 text-center">
                    No courses found for this class.
                </div>`;
                        $('#courseGroupsContainer').append(emptyStateHtml);
                        return;
                    }

                    // Render group sections per course
                    loadedCourses.forEach(function (course) {
                        // Filter saved rules matching this specific course
                        let courseRules = existingRules.filter(rule => rule.course_id == course.id);
                        renderCourseGroup(course, courseRules);
                    });
                },
                error: function () {
                    alert('Error loading course rules.');
                }
            });
        });

        function renderCourseGroup(course, existingRules = []) {
            const groupHtml = `
                    <div class="card mb-4 course-group" data-course-id="${course.id}">
                        <div class="card-header bg-light d-flex justify-content-between align-items-center">
                            <h6 class="mb-0 fw-bold text-primary">
                                <i class="bi bi-journal-bookmark me-1"></i> ${course.course_name}
                            </h6>
                            <button type="button" class="btn btn-sm btn-outline-primary addGradeRowBtn" data-course-id="${course.id}">
                                + @lang('localizationkeys.AddGrade')
                            </button>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <table class="table table-bordered text-center align-middle mb-0">
                                    <thead class="table-light">
                                        <tr>
                                            <th style="width: 50px;">#</th>
                                            <th>@lang('localizationkeys.MinMark')</th>
                                            <th>@lang('localizationkeys.MaxMark')</th>
                                            <th>@lang('localizationkeys.GradePoint')</th>
                                            <th style="width: 100px;">@lang('localizationkeys.Actions')</th>
                                        </tr>
                                    </thead>
                                    <tbody class="gradeRowsBody">
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                `;

            $('#courseGroupsContainer').append(groupHtml);

            // If existing rules are returned from DB, populate them; otherwise render 1 blank row
            if (existingRules.length > 0) {
                existingRules.forEach(function (rule) {
                    addGradeRowToCourse(course.id, rule);
                });
            } else {
                addGradeRowToCourse(course.id);
            }
        }

        function addGradeRowToCourse(courseId, ruleData = null) {
            const $targetBody = $(`.course-group[data-course-id="${courseId}"] .gradeRowsBody`);
            const rowNumber = $targetBody.find('tr').length + 1;

            const minMark = ruleData ? ruleData.min_mark : '';
            const maxMark = ruleData ? ruleData.max_mark : '';
            const grade = ruleData ? ruleData.grade : '';
            const ruleId = ruleData ? ruleData.id : '';

            const rowHtml = `
                    <tr>
                        <td class="row-index">${rowNumber}</td>
                        <td>
                            <input type="hidden" name="grades[${gradeIndex}][id]" value="${ruleId}">
                            <input type="hidden" name="grades[${gradeIndex}][course_id]" value="${courseId}">

                            <input type="number" name="grades[${gradeIndex}][min_mark]" class="form-control" value="${minMark}" required min="0" max="100">
                        </td>
                        <td>
                            <input type="number" name="grades[${gradeIndex}][max_mark]" class="form-control" value="${maxMark}" required min="0" max="100">
                        </td>
                        <td>
                            <input type="text" name="grades[${gradeIndex}][grade]" class="form-control" value="${grade}" placeholder="e.g. A, B, 4.0" required>
                        </td>
                        <td>
                            <button type="button" class="btn btn-outline-danger btn-sm deleteRowBtn">
                                Delete
                            </button>
                        </td>
                    </tr>
                `;

            $targetBody.append(rowHtml);
            gradeIndex++;
        }

        $(document).on('click', '.addGradeRowBtn', function () {
            const courseId = $(this).data('course-id');
            addGradeRowToCourse(courseId);
        });

        $(document).on('click', '.deleteRowBtn', function () {
            const $tbody = $(this).closest('tbody');
            $(this).closest('tr').remove();

            $tbody.find('tr').each(function (index) {
                $(this).find('.row-index').text(index + 1);
            });
        });
    </script>

@endsection