pipeline {
  agent {
    kubernetes {
      yaml """
apiVersion: v1
kind: Pod
spec:
  containers:
  - name: kaniko
    image: gcr.io/kaniko-project/executor:latest
    args:
    - --context=.
    - --dockerfile=Dockerfile
    - --destination=mubashirjamy/googlebooks:\${BUILD_NUMBER}
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
"""
    }
  }
  stages {
    stage('Build & Push') {
      steps {
        container('kaniko') {
          sh '/kaniko/executor'
        }
      }
    }
  }
}
