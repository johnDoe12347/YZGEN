@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

            <div class="row pt-2">

                <div class="col ps-4">

                    <p class="mt-3 fw-bold" style="font-size:20px">
                        School Location List
                    </p>

                    @include('session-messages')

                    <div class="mb-2 bg-white-10 p-3" style="border-radius:10px">

                        {{-- <div class="d-flex justify-content-end mb-3">

                            <a href="{{ route('schoolLocations.create') }}"
                               class="btn btn-outline-primary">
                                Add New
                            </a>

                        </div> --}}

                        <div class="bg-white card border shadow-sm p-3">

                            <div class="card-body table-responsive">

                                <table class="table">

                                    <thead>
                                        <tr>
                                            <th>No</th>
                                            <th>School Name</th>
                                            <th>Open Time</th>
                                            <th>Close Time</th>
                                            <th>Late After</th>
                                            <th>Early Out Before</th>
                                            <th>Latitude</th>
                                            <th>Longitude</th>
                                            <th>Radius</th>
                                            <th>Actions</th>
                                        </tr>
                                    </thead>

                                    <tbody>

                                        @forelse($schoolLocations as $index => $location)

                                        <tr>

                                            <td>{{ $index + 1 }}</td>

                                            <td>{{ $location->school_name }}</td>

                                            <td>{{ $location->school_open_time }}</td>

                                            <td>{{ $location->school_close_time }}</td>

                                            <td>{{ $location->late_after }}</td>

                                            <td>{{ $location->early_out_before }}</td>

                                            <td>{{ $location->latitude }}</td>

                                            <td>{{ $location->longitude }}</td>

                                            <td>{{ $location->allowed_radius }} m</td>

                                            <td>

                                                <div class="btn-group">

                                                    <a href="{{ route('schoolLocations.edit', $location->id) }}"
                                                       class="btn btn-sm btn-outline-primary">
                                                        Edit
                                                    </a>

                                                    {{-- <form action="{{ route('schoolLocations.destroy', $location->id) }}"
                                                          method="POST"
                                                          onsubmit="return confirm('Are you sure?')">

                                                        @csrf
                                                        @method('DELETE')

                                                        <button type="submit"
                                                                class="btn btn-sm btn-outline-danger">
                                                            Delete
                                                        </button> --}}

                                                    </form>

                                                </div>

                                            </td>

                                        </tr>

                                        @empty

                                        <tr>
                                            <td colspan="8"
                                                class="text-center text-muted">
                                                No Data Found
                                            </td>
                                        </tr>

                                        @endforelse

                                    </tbody>

                                </table>

                            </div>

                        </div>

                    </div>

                </div>

            </div>

            @include('layouts.footer')

        </div>

    </div>
</div>

@endsection