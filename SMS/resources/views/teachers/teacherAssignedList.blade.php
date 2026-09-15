@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <h3 class="my-3">@lang('localizationkeys.AssignedTeacherList')</h3>
                 @include('session-messages')
                <!-- Filter Form -->
                <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                    <form method="GET" action="{{ route('assigned.teachers.index') }}" class="row mb-4 ">
                        <div class="col-md-4 col-lg-3">
                            <label for="position" class="form-label">@lang('localizationkeys.FilterByPosition')</label>
                            <select name="position" id="position" class="form-select" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.AllPositions')</option>
                                @foreach($positions as $pos)
                                    <option value="{{ $pos }}" {{ $selected_position == $pos ? 'selected' : '' }}>
                                        {{ $pos }}
                                    </option>
                                @endforeach
                            </select>
                        </div>
                        <div class="col-md-4 col-lg-3">
                            <label for="search" class="form-label">@lang('localizationkeys.SearchTeacher')</label>
                            <input type="text" id="search" name="search" class="form-control"
                                value="{{ request('search') }}" placeholder="@lang('localizationkeys.EnterTeacherName')">
                        </div>
                        <div class="col d-flex justify-content-end align-items-end">
                            <a href="{{ route('assigned-teacher.create') }}" class="btn btn-outline-primary mt-1">
                                @lang('localizationkeys.AssignNew')
                            </a>
                        </div>
                    </form>

                    <!-- Grouped Teacher Assignment Display -->
                    @if($assigned_teachers->count())
                        <div class="table-responsive">
                            @php
                                $grouped = $assigned_teachers->getCollection()->groupBy('teacher.id');
                                // use ->getCollection() to group only current page's items
                                $Tindex = ($assigned_teachers->currentPage() - 1) * $assigned_teachers->perPage();
                                // keeps teacher numbering correct across pages
                            @endphp

                            @foreach($grouped as $teacherId => $assignments)
                                @php
                                    $firstItem = $assignments->first();
                                    $teacher = $firstItem ? $firstItem->teacher : null;
                                @endphp
                                <div class="mb-2">
                                    <div class="bg-light d-flex flex-wrap justify-content-between align-items-center px-3 py-2">
                                        <h5 class="mb-0 fs-6 fs-md-5">
                                            ({{ ++$Tindex }}) {{ $teacher->first_name }}
                                            <small class="text-muted fs-7 fs-md-6">({{ $teacher->teacher_level }})</small>
                                        </h5>
                                        <span class="text-muted fs-7 fs-md-6">Assigned: {{ $assignments->count() }}</span>
                                    </div>
                                    <div class="table-responsive">
                                        <table class="table table-bordered table-hover align-middle bg-white-10 ">
                                            <thead class="table-secondary">
                                                <tr>
                                                    <th>#</th>
                                                    <th>@lang('localizationkeys.Class')</th>
                                                    <th>@lang('localizationkeys.Course')</th>
                                                    <th>@lang('localizationkeys.MainSubject')</th>
                                                    <th>@lang('localizationkeys.Actions')</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                @foreach($assignments as $i => $assign)
                                                    <tr>
                                                        <td>{{ $i + 1 }}</td>
                                                        <td>{{ $assign->schoolClass->class_name ?? '-' }}</td>
                                                        <td>{{ $assign->courses->course_name ?? '-' }}</td>
                                                        <td>
                                                            <span
                                                                class="{{ $assign->is_main_on_class_subject ? 'text-success' : 'text-muted' }}">
                                                                {{ $assign->is_main_on_class_subject ? 'Yes' : 'No' }}
                                                            </span>
                                                        </td>
                                                        <td>
                                                            <a href="{{ route('assigned-teacher.edit', $assign->id) }}"
                                                                class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                                            <form action="{{ route('assigned-teacher.destroy', $assign->id) }}"
                                                                method="POST" class="d-inline">
                                                                @csrf
                                                                @method('DELETE')
                                                                <button class="btn btn-sm btn-outline-danger"
                                                                    onclick="return confirm('Are you sure?')">@lang('localizationkeys.Delete')</button>
                                                            </form>
                                                        </td>
                                                    </tr>
                                                @endforeach
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            @endforeach
                        </div>
                        <div class="mt-3">
                            {{ $assigned_teachers->links() }}
                        </div>
                    @else
                        <div class="alert alert-warning mt-4">No teacher assignments found.</div>
                    @endif
                </div>
            </div>
        </div>
    </div>
    <script>
        let searchTimeout;
        document.getElementById('search').addEventListener('keyup', function () {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                this.form.submit();
            }, 500);
        });
        window.onload = function () {
            const searchInput = document.getElementById('search');
            if (searchInput) {
                searchInput.focus();
                // Move cursor to end
                const val = searchInput.value;
                searchInput.value = '';
                searchInput.value = val;
            }
        };
    </script>
@endsection