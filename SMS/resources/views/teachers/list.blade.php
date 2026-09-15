@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2" style="font-size: 14px">
                      @php
                        $role = Auth::user()->role;
                        $userRole = \App\Models\Role::where('name', $role)->first();
                    @endphp
                    <div class="col ps-4">
                        <p class="my-3 fw-bold" style="font-size: 20px">
                            @lang('localizationkeys.TeachersList')
                        </p>

                        @include('session-messages')

                        <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                            <form class="row align-items-center" action="{{ route('teacher.list') }}" method="GET">
                                {{-- Position Filter --}}
                                <div class="col-12 col-md-4 col-lg-3">
                                    <select class="form-select" name="position" style="outline: none; box-shadow: none;"
                                        id="positionFilter" onchange="this.form.submit()">
                                        <option value="">Filter by Position</option>
                                        @foreach ($positions as $position)
                                            <option value="{{ $position }}" {{ request('position') == $position ? 'selected' : '' }}>
                                                {{ $position }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>

                                {{-- Search Bar for Name or NRC/TRC --}}
                                <div class="col-12 col-md-4 col-lg-3 mt-2 mt-md-0">
                                    <div class="input-group">
                                        <span class="input-group-text bg-white border-end-0">
                                            <i class="fa-solid fa-magnifying-glass" style="color: grey"></i>
                                        </span>
                                        <input type="text" class="form-control border-start-0" id="teacherSearchInput"
                                            name="search" placeholder="{{ __('localizationkeys.SearchByName') }}"
                                            value="{{ request('search') }}" style="outline: none; box-shadow: none;" >
                                    </div>
                                </div>

                               @if (Auth::check() && Auth::user()->role == 'Admin' || (Auth::check() && $userRole && $userRole->is_system_admin))
                                      <div class="col d-flex justify-content-end align-items-center mt-2 mt-md-0">
                                        <a href="{{ route('teacher.create') }}" class="btn btn-outline-primary btn">
                                           @lang('localizationkeys.AddNew')
                                        </a>
                                    </div>
                                @endif
                            </form>

                            <div id="teacherTableContainer" class="bg-white border card shadow-sm p-3 mt-3">
                                <div class="card-body table-responsive">
                                @if($teachers->isNotEmpty())
                                    <table class="table">
                                        <thead>
                                            <tr>
                                                <th scope="col"></th>
                                                <th scope="col">@lang('localizationkeys.Name')</th>
                                                <th scope="col">@lang('localizationkeys.Position')</th>
                                                <th scope="col">@lang('localizationkeys.TRC')</th>
                                                <th scope="col">@lang('localizationkeys.Subjects')</th>
                                                <th scope="col">@lang('localizationkeys.Class')</th>
                                                <th scope="col">@lang('localizationkeys.Phone')</th>
                                                <th scope="col">@lang('localizationkeys.Actions')</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            @foreach ($teachers as $index => $teacher)
                                                @php
                                                    $teacherAssignments = $assignments[$teacher->id] ?? collect([]);
                                                    $assignment = $teacherAssignments->first();
                                                @endphp
                                                <tr>
                                                    <td>{{ $teachers->firstItem() + $index }}</td>
                                                    <td><a href="{{ route('teacher.profile', $teacher->id) }}"
                                                        role="button"
                                                        class="text-decoration-none link-dark">{{ $teacher->first_name }}
                                                    </a></td>
                                                    <td>{{ $teacher->teacher_level ?? 'N/A' }}</td>
                                                    <td>
                                                        {{ $teacher->trc !== '-' ? ($teacher->trc ?? $teacher->zip) : $teacher->zip }}
                                                    </td>
                                                    <td>{{ $assignment && $assignment->is_main_on_class_subject ? ($assignment->courses->course_name ?? 'N/A') : 'N/A' }}
                                                    </td>
                                                    <td>{{ $assignment && $assignment->schoolClass ? $assignment->schoolClass->class_name : 'N/A' }}
                                                    </td>
                                                    <td>{{ $teacher->phone ?? 'N/A' }}</td>
                                                    <td>
                                                        <div class="btn-group" role="group">
                                                            <a href="{{ route('staffAttendance.showStaffAttendanceById', ['id' => $teacher->id]) }}"
                                                                role="button" class="btn btn-sm btn-outline-primary"> @lang('localizationkeys.Attendance')</a>
                                                            <a href="{{ route('teacher.profile', $teacher->id) }}"
                                                                class="btn btn-sm btn-outline-primary">
                                                                @lang('localizationkeys.Profile')
                                                            </a>
                                                           @if(
                                                                    Auth::check() && 
                                                                    (
                                                                        Auth::user()->role == 'Admin' || 
                                                                        ($userRole && $userRole->is_system_admin) || 
                                                                        Auth::user()->can('edit users')
                                                                    )
                                                                )
                                                                <a href="{{ route('teacher.edit', $teacher->id) }}"
                                                                    class="btn btn-sm btn-outline-primary">
                                                                    @lang('localizationkeys.Edit')
                                                                </a>
                                                                <form action="{{ route('teacher.destroy', $teacher->id) }}"
                                                                    method="POST" style="display:inline;"
                                                                    onsubmit="return confirm('Are you sure you want to delete this record?');">
                                                                    @csrf
                                                                    @method('DELETE')
                                                                    <button type="submit" class="btn btn-sm btn-outline-danger">
                                                                        @lang('localizationkeys.Delete')
                                                                    </button>
                                                                </form>
                                                            @endcan
                                                        </div>
                                                    </td>
                                                </tr>
                                            @endforeach
                                        </tbody>
                                    </table>
                                @else
                                    <div class="alert alert-info text-center">@lang('localizationkeys.NoDataFound')</div>
                                @endif
                            </div>
                           @if ($teachers->count() > 0)
                            <div class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center">

                                <p class="fw-bold mb-0">
                                    Total:
                                    <span class="text">
                                        {{ $teachers->total() }}
                                    </span>
                                    Teachers
                                </p>

                                {{ $teachers->appends(request()->query())->links() }}

                            </div>
                            @endif
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
<script>
    document.addEventListener('DOMContentLoaded', function() {
    const searchInput = document.getElementById('teacherSearchInput');
    let debounceTimer;

    searchInput.addEventListener('keyup', function () {
        clearTimeout(debounceTimer);
        if (e.key === 'Enter') {
                this.form.submit();
            } 
    });
        // Focus on input after page reload
        if (searchInput.value) {
            searchInput.focus();
            // Move cursor to the end
            const val = searchInput.value;
            searchInput.value = '';
            searchInput.value = val;
        }
    });
</script>

@endsection